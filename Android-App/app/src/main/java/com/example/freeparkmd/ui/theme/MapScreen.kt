// Kartenansicht erstellen:
package com.example.freeparkmd.app.ui.theme
import org.maplibre.android.maps.Style
// Bei Magdeburg starten:
import org.maplibre.android.camera.CameraPosition
import org.maplibre.android.geometry.LatLng
// Button einbauen:
import androidx.compose.foundation.layout.Box
import androidx.compose.foundation.layout.padding
import androidx.compose.material3.Button
import androidx.compose.material3.Text
import androidx.compose.material3.ButtonDefaults
import androidx.compose.material3.MaterialTheme
import androidx.compose.ui.Alignment
import androidx.compose.ui.unit.dp
import android.widget.Toast
// Android-Funktionen verfügbar machen:
import android.Manifest
import android.content.pm.PackageManager
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.core.content.ContextCompat
import com.example.freeparkmd.location.CurrentLocationProvider
import android.content.Context
import androidx.compose.foundation.layout.statusBarsPadding

import androidx.compose.foundation.layout.fillMaxSize
import androidx.compose.runtime.Composable
import androidx.compose.runtime.DisposableEffect
import androidx.compose.runtime.remember
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.viewinterop.AndroidView
import androidx.lifecycle.Lifecycle
import androidx.lifecycle.LifecycleEventObserver
import androidx.lifecycle.compose.LocalLifecycleOwner
import org.maplibre.android.MapLibre
import org.maplibre.android.maps.MapView

import android.location.Location
import androidx.compose.runtime.mutableStateOf
import com.example.freeparkmd.location.InstallationIdProvider
import com.example.freeparkmd.location.ParkingReport
import com.example.freeparkmd.location.ParkingReportApi
import java.util.UUID
import com.example.freeparkmd.location.PendingReportStore
import com.example.freeparkmd.location.SendResponse


import com.example.freeparkmd.controller.ReportController
import androidx.compose.runtime.LaunchedEffect
import androidx.compose.foundation.layout.Column
import androidx.compose.material3.Surface

//Maplibre-Kartenbibliothek-Improts:
import org.maplibre.android.style.sources.GeoJsonSource
import org.maplibre.android.style.layers.CircleLayer
import org.maplibre.android.style.layers.PropertyFactory
import org.maplibre.android.style.sources.GeoJsonOptions
import org.maplibre.android.style.expressions.Expression
import org.maplibre.android.style.layers.SymbolLayer

import com.example.freeparkmd.ui.reportsToGeoJson

/*
zeigt eine interaktive MapLibre-Karte in der App an.
mit 'remember' behält die Compose die Ansicht von einer Android-'MapView',
damit die Karte bei der Aktualisierung nicht neu erstellt werden muss.
Sobald die Karte bereit ist, wird der Demo-Stil aus dem Internet geladen.
AndroidView bindet die Karte ein & MapLibre verarbeitet Verschieben und Zoomen.
Um den Lebenszyklus von der Karte wird auch gekümmert, z.B. wenn die App in
den Hintergrund geschickt wird, leitet die Funktion die Pause und den Stopp
an die Karte weiter.
*/
@Composable // Toolkit von Google zur Erstellung von UI
fun MapScreen(modifier: Modifier = Modifier) {
    val context = LocalContext.current
    val lifecycle = LocalLifecycleOwner.current.lifecycle

    // Standortklasse einmal erstellen und bei UI-Aktualisierungen behalten:
    val locationProvider = rememberLocationProvider(context)

    // Eine noch nicht bestätigte Meldung behalten:
    val reportStore = remember { PendingReportStore(context) }
    val reportApi = remember { ParkingReportApi() }
    val idProvider = remember { InstallationIdProvider(context) }
    // Diese Helfer an den Controller übergeben
    val reportController = remember(
        reportApi,
        locationProvider,
        idProvider,
        reportStore
    ) {
        ReportController(
            api = reportApi,
            locationProvider = locationProvider,
            idProvider = idProvider,
            reportStore = reportStore
        )
    }

    val pendingReport = remember {
        mutableStateOf<ParkingReport?>(reportStore.load())
    }

    // Merken, ob gerade gesucht oder gesendet wird:
    val isLocating = remember { mutableStateOf(false) }
    val isSending = remember { mutableStateOf(false) }

    // Beim Öffnen der Ansicht einmal laden.
    LaunchedEffect(reportController) {
        reportController.loadReports()
    }

    // Ausstehende Ergebnisse beim Entfernen der Ansicht verwerfen.
    DisposableEffect(reportController) {
        onDispose {
            reportController.invalidatePendingLoad()
        }
    }

    // Hinweis anzeigen, wenn die Standortdienste ausgeschaltet sind:
    fun LocationDisabledMsg() {
        Toast.makeText(context, "Bitte Standort einschalten.", Toast.LENGTH_LONG).show()
    }

    fun sendPendingReport() {
        val report = pendingReport.value

        if (report == null || isSending.value) return
        isSending.value = true

        class SendResult : ParkingReportApi.SendResult {

            override fun onResponse(response: SendResponse) {
                isSending.value = false

                // Den HTTP-Status aus der Antwort für die bestehenden Prüfungen verwenden.
                val status = response.status

                val msg: String
                if (status == 201 || status == 200) {
                    // Die Speicherung wurde bestätigt.
                    reportStore.clear()
                    pendingReport.value = null
                    msg = "Parkmöglichkeit erfolgreich gemeldet"
                }
                else if (status == 400 || status == 409 || status == 422) {
                    // Eine ausdrücklich abgelehnte Meldung nicht unverändert wiederholen.
                    reportStore.clear()
                    pendingReport.value = null

                    // Für die Ablehnung einen verständlichen Hinweis anzeigen.
                    msg = when (status) {
                        400 -> "Die Meldung enthält ungültige Daten und wurde abgelehnt."
                        // Der Fehlercode unterscheidet einen Sperrradius von anderen Konflikten.
                        409 -> when (response.errorCode) {
                            "MELDUNG_IN_DER_NAEHE" ->
                                "Von dieser App wurde in der Nähe bereits eine Parkmöglichkeit gemeldet."
                            "MELDUNGS_ID_KONFLIKT" ->
                                "Die Meldungs-ID wurde bereits für andere Daten verwendet."
                            else ->
                                "Die Meldung wurde wegen eines Konflikts abgelehnt."
                        }
                        422 -> "Nur in Magdeburg melden. Bitte Standort prüfen."
                        else -> "Die Meldung wurde abgelehnt."
                    }
                }
                else {
                    // Bei unklarem Ergebnis dieselbe Meldung für einen Wiederholungsversuch behalten.
                    msg = "Keine Bestätigung. Zum Wiederholen erneut tippen"
                }
                Toast.makeText(context, msg, Toast.LENGTH_LONG).show()
            }

            override fun onError(message: String) {
                isSending.value = false
                // pendingReport bleibt für den nächsten Versuch gespeichert:
                Toast.makeText(context, message, Toast.LENGTH_LONG).show()
            }
        }

        val result = SendResult()
        reportApi.sendInBackground(report, result)
    }


    // Prüfen ob die Standortabfrage gestartet werden kann:
    fun startLocationReport() {

        if (lifecycle.currentState.isAtLeast(Lifecycle.State.RESUMED) == false) {
            return
        }

        if (isLocating.value || isSending.value) {
            return
        }

        // Bei einer Wiederholung keine neuen IDs oder Koordinaten erzeugen:
        if (pendingReport.value != null) {
            sendPendingReport()
            return
        }

        isLocating.value = true

        class StandortResult : CurrentLocationProvider.LocationResult {

            override fun onSuccess(location: Location) {
                isLocating.value = false

                val report = ParkingReport(
                    UUID.randomUUID().toString(),
                    idProvider.getInstallationId(),
                    location.latitude,
                    location.longitude
                )
                
                // Vor dem Senden speichern:
                reportStore.save(report)
                pendingReport.value = report
                sendPendingReport()
            }

            override fun onError(message: String) {
                isLocating.value = false
                Toast.makeText(context, message, Toast.LENGTH_LONG).show()
            }
        }

        val result = StandortResult()
        locationProvider.requestCurrentLocation(result)
    }

    // Launcher:
    val locationPermissionLauncher = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.RequestMultiplePermissions()
    ) { permissions ->

        val exactGranted = permissions[Manifest.permission.ACCESS_FINE_LOCATION]

        if (exactGranted == true) {
            startLocationReport()
        } else {
            Toast.makeText(
                context,
                "Zum Melden bitte genauen Standort erlauben.",
                Toast.LENGTH_LONG
            ).show()
        }
    }

    
    val loadedStyle = remember(context, lifecycle) {
        mutableStateOf<Style?>(null)
    }

    val mapView = remember(context, lifecycle) {
        MapLibre.getInstance(context)
        MapView(context).apply {
            onCreate(null)
            getMapAsync { map ->
                // Link lädt den Stil der Basiskarte
                // Nach dem Laden, wird eigene Meldungsebene ergänzt.
                map.setStyle("https://tiles.openfreemap.org/styles/liberty") { style ->
                    // Anfangs leere Liste für Meldungspositionen anlegen.
                    // Die Datenquelle speichert Punkte; sie zeichnet selbst nichts.
                    val source = GeoJsonSource(
                        "reports-source",
                        """{"type":"FeatureCollection","features":[]}""",
                        // Nahe Meldungen abhängig von der Zoomstufe bündeln:
                        GeoJsonOptions().withCluster(true)  // Gruppierung aktivieren
                                        .withClusterRadius(50)  // Radius vonn 50 BildschirmPixeln
                                        .withClusterMaxZoom(14) // ab Zoomstufe 15 erscheinen Einzelmeldungen
                    )
                    style.addSource(source)

                    // Eigene Darstellungsebene für die Meldungspositionen anlegen:
                    val layer = CircleLayer("reports-layer", "reports-source")
                    layer.setProperties(
                        PropertyFactory.circleColor("#D32F2F"),
                        PropertyFactory.circleRadius(6f),
                        PropertyFactory.circleStrokeColor("#FFFFFF"),
                        PropertyFactory.circleStrokeWidth(2f)
                    )
                    // Meldungsebene über den vorhandenen Kartenebenen hinzufügen:
                    style.addLayer(layer)

                    // Nur Einzelmeldungen als kleine rote Punkte darstellen:
                    layer.setFilter(Expression.not(Expression.has("point_count")))
                    // Gruppen als größere blaue Kreise darstellen:
                    val clusters = CircleLayer("reports-clusters", "reports-source")
                    clusters.setFilter(Expression.has("point_count"))
                    clusters.setProperties(
                        PropertyFactory.circleColor("#15a1c0"),
                        PropertyFactory.circleRadius(20f),
                        PropertyFactory.circleStrokeColor("#bdafaf"),
                        PropertyFactory.circleStrokeWidth(2f)
                    )
                    style.addLayer(clusters)

                    // Anzahl der enthaltenen Meldungen auf dem Kreis schreiben:
                    val counts = SymbolLayer("reports-cluster-count", "reports-source")
                    counts.setFilter(Expression.has("point_count"))
                    counts.setProperties(
                        PropertyFactory.textFont(arrayOf("Noto Sans Regular")),
                        PropertyFactory.textField(Expression.toString(Expression.get("point_count"))),
                        PropertyFactory.textSize(14f),
                        PropertyFactory.textColor("#ffffff"),
                        PropertyFactory.textAllowOverlap(true),
                        PropertyFactory.textIgnorePlacement(true)
                    )
                    style.addLayer(counts)

                    // Meldungsdaten können eingetragen werden 
                    loadedStyle.value = style
                }

                // Beim Start unsere Stadtansicht anzeigen:
                map.cameraPosition = CameraPosition.Builder()
                    .target(LatLng(52.1205, 11.6276))
                    .zoom(14.0)
                    .build()
            }
        }
    }

    // Punkte aktualisieren, sobald Kartenstil oder Meldungen wechseln.
    LaunchedEffect(loadedStyle.value, reportController.reports) {
        val style = loadedStyle.value ?: return@LaunchedEffect

        // Unsere vorhandene Meldungsdatenquelle auswählen.
        val source = style.getSourceAs<GeoJsonSource>("reports-source")
            ?: return@LaunchedEffect

        // Bisherige Punkte durch die aktuelle Meldungsliste ersetzen.
        source.setGeoJson(
            reportsToGeoJson(reportController.reports)
        )
    }

    DisposableEffect(lifecycle, mapView) {
        val observer = LifecycleEventObserver { _, event ->
            when(event) {
                Lifecycle.Event.ON_START -> mapView.onStart()
                Lifecycle.Event.ON_RESUME -> mapView.onResume()
                Lifecycle.Event.ON_PAUSE -> {
                    locationProvider.cancelLocationRequest()
                    isLocating.value = false
                    mapView.onPause()
                }
                Lifecycle.Event.ON_STOP -> mapView.onStop()
                else -> Unit
            }
        }
        lifecycle.addObserver(observer)

        onDispose {
            locationProvider.cancelLocationRequest()
            isLocating.value = false
            lifecycle.removeObserver(observer)

            if (lifecycle.currentState.isAtLeast(Lifecycle.State.RESUMED)) {
                mapView.onPause()
            }
            if (lifecycle.currentState.isAtLeast(Lifecycle.State.STARTED)) {
                mapView.onStop()
            }
            // Verweis auf den Kartenstil freigeben.
            loadedStyle.value = null
            mapView.onDestroy()
        }
    }


    /*
    Die Box legt Karte und Button übereinander. Der Abstand
    nach unten lässt Platz für die Quellenangabe (und es ist
    schöner so).
    */
    Box(modifier = modifier.fillMaxSize()) {
        AndroidView(
            factory = { mapView },
            modifier = modifier.fillMaxSize(),
        )
            // Abrufstatus und Aktualisierung über der Karte anzeigen.
            Surface(
                modifier = Modifier
                    .align(Alignment.TopCenter)
                    .statusBarsPadding()
                    .padding(16.dp)
            ) {
                Column(modifier = Modifier.padding(12.dp)) {
                    Text("Info: Meldungen sind keine Aussagen zu freien Stellplätze oder Parkberechtigung.")

                    if (reportController.isLoading) {
                        Text("Meldungen werden geladen …")
                    }

                    reportController.errorMessage?.let { message ->
                        Text(message)
                    }

                    Button(
                        onClick = { reportController.loadReports() },
                        enabled = !reportController.isLoading
                    ) {
                        Text(
                            if (reportController.errorMessage != null)
                                "Erneut versuchen"
                            else
                                "Aktualisieren"
                        )
                    }
                }
            }
            
        // Der Button liegt über der Karte:
        Button(
            onClick = {
                // Überprüfen ob die App über 'context' den genauen Standort hat:
                var exactGranted = false
                if (ContextCompat.checkSelfPermission(context, Manifest.permission.ACCESS_FINE_LOCATION)
                == PackageManager.PERMISSION_GRANTED)
                {
                    exactGranted = true
                }
                // Überprüfen ob die App über 'context' den ungefähren Standort hat:
                var coarseGranted = false
                if (ContextCompat.checkSelfPermission(context, Manifest.permission.ACCESS_COARSE_LOCATION)
                == PackageManager.PERMISSION_GRANTED)
                {
                    coarseGranted = true
                }

                // Eine ausstehende Meldung hat bereits einen Standort und benötigt keinen neuen.
                if (exactGranted || pendingReport.value != null) {
                    startLocationReport()
                }
                else {
                    // packt die zwei Berechtigungen in ein Array und übergibt es an den Launcher:
                    locationPermissionLauncher.launch(arrayOf(
                        Manifest.permission.ACCESS_FINE_LOCATION,
                        Manifest.permission.ACCESS_COARSE_LOCATION
                    ))
                }
            },
            // Den deaktivierten Button und seinen Status gut lesbar darstellen.
            colors = ButtonDefaults.buttonColors(
                disabledContainerColor = MaterialTheme.colorScheme.primaryContainer,
                disabledContentColor = MaterialTheme.colorScheme.onPrimaryContainer
            ),
            // Während Standortsuche oder Übertragung weitere Klicks verhindern
            enabled = !isLocating.value && !isSending.value,
            modifier = Modifier
                .align(Alignment.BottomCenter)
                .padding(bottom = 40.dp)
        )
        {
            // Während der Übertragung den laufenden Zustand anzeigen
            Text(
                if (isSending.value) {
                    "Meldung wird gesendet …"
                } else {
                    "kostenloser Parkplatz melden"
                }
            )
        }
    }
}

@Composable
fun rememberLocationProvider(context: Context): CurrentLocationProvider {
    return remember(context) {
        CurrentLocationProvider(context)
    }
}
