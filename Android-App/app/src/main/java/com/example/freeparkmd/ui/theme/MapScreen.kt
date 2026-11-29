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

    val pendingReport = remember {
        mutableStateOf<ParkingReport?>(reportStore.load())
    }

    // Merken, ob gerade gesucht oder gesendet wird:
    val isLocating = remember { mutableStateOf(false) }
    val isSending = remember { mutableStateOf(false) }

    val reportApi = remember { ParkingReportApi() }
    val idProvider = remember { InstallationIdProvider(context) }

    // Hinweis anzeigen, wenn die Standortdienste ausgeschaltet sind:
    fun LocationDisabledMsg() {
        Toast.makeText(context, "Bitte Standort einschalten.", Toast.LENGTH_LONG).show()
    }

    fun sendPendingReport() {
        val report = pendingReport.value

        if (report == null || isSending.value) return
        isSending.value = true

        class SendResult : ParkingReportApi.SendResult {

            override fun onResponse(status: Int) {
                isSending.value = false

                val msg: String
                if (status == 201 || status == 200) {
                    reportStore.clear()
                    pendingReport.value = null
                    msg = "Parkmöglichkeit erfolgreich gemeldet"
                }
                else if (status == 400 || status == 409 || status == 422) {
                    // Das Backend hat die Meldung ausdrücklich abgelehnt:
                    reportStore.clear()
                    pendingReport.value = null
                    msg = "Meldung abgelehnt. HTTP-Status: $status"
                }
                else {
                    // Bei unklarem Ergebnis dieselbe Meldung behalten:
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

    val mapView = remember(context, lifecycle) {
        MapLibre.getInstance(context)
        MapView(context).apply {
            onCreate(null)
            getMapAsync { map ->
                map.setStyle("https://tiles.openfreemap.org/styles/liberty")

                // Beim Start die Stadtansicht von Magdeburg anzeigen:
                map.cameraPosition = CameraPosition.Builder()
                    .target(LatLng(52.1205, 11.6276))
                    .zoom(14.0)
                    .build()
            }
        }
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

                if (exactGranted) {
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
            modifier = Modifier
                .align(Alignment.BottomCenter)
                .padding(bottom = 40.dp)
        )
        {
            Text("kostenloser Parkplatz melden")
        }
    }
}

@Composable
fun rememberLocationProvider(context: Context): CurrentLocationProvider {
    return remember(context) {
        CurrentLocationProvider(context)
    }
}