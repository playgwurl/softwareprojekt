package com.example.freeparkmd.location

import android.content.Context  // Zugriff auf die Android-Systemdienste.
import android.location.LocationManager // Zugriff auf Android-Dienst für Standortfkt.
import androidx.core.location.LocationManagerCompat // Android-Hilfsklasse zum Prüfen ob der Standort eingeschaltet ist.
import android.os.Handler  // Plant den Abbruch nach einer bestimmten Wartezeit ein.
import android.os.Looper  // Geplante Abbruch muss in der Oberfläche der App ausgeführt werden.
import androidx.core.os.CancellationSignal  // Gibt der Standortabfrage das Signal um aufzuhören/abzubrechen.
import android.Manifest
import android.content.pm.PackageManager
import androidx.core.content.ContextCompat
import android.location.Location
import android.os.SystemClock


/*
Prüft ob die Standortdieste eingeschaltet sind.
Einmalig einen aktuellen Standort abfragen, mit Timeout!
Prüft die Koordinaten, Genauigkeit und Alter des Messwerts.
Bricht bei einem Fehler ab.
*/
class CurrentLocationProvider(context: Context) {
    
    // Aus 'context' den Kontext der gesamten App holen und speichern:
    private val appContext = context.applicationContext

    // Nach der Wartezeit soll die Standortabfrage abbrechen:
    private val timeoutMS= 15_000L  // Zeit in Millisekunden, 'L' für Ganzzahltyp 'Long'
    // Abbruch zeitlich einplanen mir 'Handler':
    private val handler = Handler(Looper.getMainLooper())
    // um SPÄTER das Signal zum Abbrechen der Abfrage speichern:
    private var cancellationSignal: CancellationSignal? = null
    // um SPÄTER die Aufgabe für den Timeout Abbruch:
    private var timeoutTask: Runnable? = null


    /* 
    Die Standortverwaltung des Geräts holen
    */
    private fun getLocationManager(): LocationManager {
        // Android nach dem Standortdienst fragen:
        val service = appContext.getSystemService(Context.LOCATION_SERVICE)
        // Dienst als LocationManager zurückgeben:
        return service as LocationManager
    }

    /* 
    Prüfen, ob die Standortdienste eingeschaltet sind
    */
    fun isLocationEnabled(): Boolean {
        val locationManager = getLocationManager()

        val locationEnabled = LocationManagerCompat.isLocationEnabled(locationManager)

        if (locationEnabled == true) {
            return true
        } else {
            return false
        }
    }

    /* 
    Prüfen ob die genaue Standortberechtigung erteilt wird
    */
    private fun hasLocationPermission() : Boolean {
        val permission = ContextCompat.checkSelfPermission(appContext, Manifest.permission.ACCESS_FINE_LOCATION)
        if (permission == PackageManager.PERMISSION_GRANTED) return true
        else return false
    }

    /* 
    Einen eingeschalteten Standortanbieter auswählen
    */
    private fun getLocationProvider() : String? {
        val locationManager = getLocationManager()
        // GPS prüfen:
        val gpsEnabled = locationManager.isProviderEnabled(LocationManager.GPS_PROVIDER)
        if (gpsEnabled) return LocationManager.GPS_PROVIDER
        // Falls GPS ausgeschaltet, den NetzwekrStandort prüfen:
        val networkEnabled = locationManager.isProviderEnabled(LocationManager.NETWORK_PROVIDER)
        if (networkEnabled) return LocationManager.NETWORK_PROVIDER
        // Kein passender Anbieter gefunden:
        else return null
    }

    /*
    Die Standortabfrage und den geplanten Timeout beenden
    */
    fun cancelLocationRequest() {
        // Anfrage abbrechen, falls es eine gibt:
        val currentSignal = cancellationSignal
        if (currentSignal != null) currentSignal.cancel()
        // Dann ist keine Abfrage mehr gespeichert:
        cancellationSignal = null

        // Timeout entfernen, falls es geplant ist:
        val currentTimeout = timeoutTask
        if (currentTimeout != null) handler.removeCallbacks(currentTimeout)
        // Dann ist kein Timeout mehr gespeichert:
        timeoutTask = null
    }

    /*
    Standort abfrage und das Ergebnis zurückgeben
    */
    interface LocationResult {
        // Wird gerufen, wenn ein Standort gefunden wurde:
        fun onSuccess(location: Location)
        // Wird gerufen, wenn ein Fehler aufgetreten ist:
        fun onError(message: String)
    }

    fun requestCurrentLocation(result: LocationResult) {
        // laufende Abfrage beenden:
        cancelLocationRequest()

        // Ohne genaue Berechtigung komplett abbrechen:
        if (hasLocationPermission() == false) {
            result.onError("Bitte den genauen Standort erlauben")
            return
        }

        // Ohne eingeschaltene Standortdiesnte auch abbrechen:
        if (isLocationEnabled() == false) {
            result.onError("Bitte Standort einschalten")
            return
        }

        val provider = getLocationProvider()
        // Ohne verfügbaren Anbieter abrechen:
        if (provider == null) {
            result.onError("Kein Standortanbieter verfügbar")
            return
        }

        // Neues Abbruchsignal für dieses Standortabfrage erstellen:
        val signal = CancellationSignal()
        // Signal speicher, damit wir die Abfrsge später abbrechen können:
        cancellationSignal = signal

        // Festlegen, was nach Ablauf der Wartezeit passieren soll:
        val timeout = Runnable { // Anweisungen für später speichern
            cancelLocationRequest()
            result.onError("Kein Standort gefunden")
        }
        // Aufgabe speichern:
        timeoutTask = timeout
        // Die Aufgabe nach der festgelegten Wartezeit ausführen lassen:
       handler.postDelayed(timeout,timeoutMS)

       // Android-Standortdienste holen:
       val locationManager = getLocationManager()
       // Ergebnis soll auf der Oberfläche der App ankommen:
       val executor = ContextCompat.getMainExecutor(appContext)
       try {
        // Android einmalig nach einem Standort fragen:
        LocationManagerCompat.getCurrentLocation(locationManager, provider, signal, executor) {
            location ->
            // Prüfen ob Anfrage noch aktiv ist:
            if (cancellationSignal == signal) {
                cancelLocationRequest()

                    // Falls Android keinen Standort liefert:
                if (location == null) {
                    result.onError("Keinen Standort gefunden")
                } else {
                    checkLocation(location, result)
                }
            }
        }
       }
       catch (error: SecurityException) {
        cancelLocationRequest()
        result.onError("Bitte die Standortberechtigung prüfen")
       }
    }


    /*
    Gefundenen Standort prüfen
    */
    private fun checkLocation(location: Location, result: LocationResult) {
        val latitude = location.latitude
        val longitude = location.longitude

        if (!latitude.isFinite() || latitude < -90 || latitude > 90) {  // 'isFinite()' prüft ob ein gültiger endl. Zahlenwert vorliegt
            result.onError("ungültiger Breitengrad")
            return
        }

        if (!longitude.isFinite() || longitude < -180 || longitude > 180) {
            result.onError("ungültiger Längengrad")
            return
        }

        if (location.hasAccuracy() == false) {
            result.onError("Die Standortgenauigkeit fehlt.")
            return
        }
        val accuracy = location.accuracy

        // Grenzwert: maximum 50m ungenau:
        if (!accuracy.isFinite() || accuracy < 0 || accuracy > 50) {
            result.onError("Standort zu ungenau")
            return
        }

        // Die Zeit seit dem Gerätenstart messen:
        val currentTime = SystemClock.elapsedRealtimeNanos()
        val locationTime = location.elapsedRealtimeNanos
        val time = currentTime - locationTime

        // Grenzwert: maximum 30s alt (1 Sekunde = 1 Milliarde Nanosekunden):
        if (time < 0 || time > 30_000_000_000L) {
            result.onError("Die Standortmesszeit ist ungültig oder zu alt.")
            return
        }

        // Alle Prüfungen bestanden: Standort weitergeben.
        result.onSuccess(location)
    }

}