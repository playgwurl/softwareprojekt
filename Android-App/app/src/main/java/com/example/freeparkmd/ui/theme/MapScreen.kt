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
                Lifecycle.Event.ON_PAUSE -> mapView.onPause()
                Lifecycle.Event.ON_STOP -> mapView.onStop()
                else -> Unit
            }
        }
        lifecycle.addObserver(observer)

        onDispose {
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
                Toast.makeText(
                    context,
                    "Meldefunktion folgt in Ticket07",
                    Toast.LENGTH_SHORT
                ).show()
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