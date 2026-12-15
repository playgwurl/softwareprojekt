package com.example.freeparkmd.location

import org.json.JSONObject
import java.net.HttpURLConnection
import java.net.URL

import android.os.Handler
import android.os.Looper
import java.io.IOException

import com.example.freeparkmd.model.MapReport
import org.json.JSONArray

import org.json.JSONException

// HTTP-Status und optionalen Fehlercode gemeinsam an die Oberfläche weitergeben.
data class SendResponse(
    val status: Int,
    val errorCode: String? = null
)

class ParkingReportApi {

    // Adresse für den Android-Emulator:
    private val address = "http://10.0.2.2:5244/api/meldungen" //10.0.2.2 erreicht den Computer

    /*
    Die Funktion gibt eine HTTP-Statusnummer zurück, bsw. 201 für eine neu gespeicherte Meldung. 
    Bei einem Verbindungsfehler entsteht eine Ausnahme, die wir beim Aufruf behandeln werden.
     */
    fun sendReport(report: ParkingReport): SendResponse {

        // Die Meldungsdaten in das vereinbarte JSON-Format umwandeln:
        val json = JSONObject()
        json.put("meldungId", report.meldungId)
        json.put("installationId", report.installationId)
        json.put("breitengrad", report.breitengrad)
        json.put("laengengrad", report.laengengrad)

        // Verbindung zum Backend vorbereiten:
        val url = URL(address)
        val connection = url.openConnection() as HttpURLConnection

        try {
            connection.requestMethod = "POST"
            connection.setRequestProperty(
                "Content-Type",
                "application/json; charset=UTF-8"
            )

            // Höchstens 10 Sekunden auf Verbindung und Antwort warten:
            connection.connectTimeout = 10_000
            connection.readTimeout = 10_000
            connection.doOutput = true

            // JSON als Bytes übertragen:
            val data = json.toString().toByteArray(Charsets.UTF_8)
            val output = connection.outputStream

            try {
                output.write(data)
            } finally {
                output.close()
            }

            // HTTP-Status und den optionalen Fehlercode aus der Antwort lesen.
            val status = connection.responseCode
            val errorCode = if (status in 400..499) {
                try {
                    connection.errorStream?.bufferedReader(Charsets.UTF_8)?.use {
                        JSONObject(it.readText())
                            .optString("fehlercode")
                            .takeIf { code -> code.isNotBlank() }
                    }
                } catch (error: JSONException) {
                    null
                } catch (error: IOException) {
                    null
                }
            } else {
                null
            }

            return SendResponse(status, errorCode)
        }
        finally {
            // Verbindung auch bei einem Fehler freigeben:
            connection.disconnect()
        }

    }

    // Beschreibt, wie wir das Übertragungsergebnis weitergeben:
    interface SendResult {
        // Status und Fehlercode gemeinsam an die Oberfläche übergeben.
        fun onResponse(response: SendResponse)
        fun onError(message: String)
    }

    
    // Ergebnis des Meldungsabrufs weitergeben.
    interface LoadResult {
        fun onSuccess(reports: List<MapReport>)
        fun onError(message: String)    
    }


    // Meldungen außerhalb des Hauptthreads laden.
fun loadInBackground(result: LoadResult) {
    val handler = Handler(Looper.getMainLooper())

    val task = Runnable {
        try {
            // Meldungen vom Backend abrufen.
            val reports = loadReports()

            // Ergebnis auf dem Hauptthread weitergeben.
            handler.post {
                result.onSuccess(reports)
            }
        } catch (error: IOException) {
            // Netzwerk- und HTTP-Fehler melden.
            handler.post {
                result.onError(
                    "Meldungen konnten nicht geladen werden. Bitte erneut versuchen."
                )
            }
        } catch (error: JSONException) {
            // Ungültige Antwortdaten melden.
            handler.post {
                result.onError(
                    "Die Antwort des Servers konnte nicht verarbeitet werden."
                )
            }
        }
    }

    // Hintergrundthread starten.
    Thread(task).start()
}

    /*
    Die Meldung außerhalb des Hauptthreads senden.
    */
    fun sendInBackground(report: ParkingReport, result: SendResult) {

        // Handler erstellen, um dem Hauptthread eine Aufgabe zu übergeben:
        val handler = Handler(Looper.getMainLooper())

        // Die Aufgabe für die Übertragung vorbereiten:
        val task = Runnable {
            try {
                val response = sendReport(report) // Meldung senden und Antwort übernehmen
                // Den Block in 'handler.post{}' in die Warteschlange des Hauptthreads packen und
                // Ergebnis auf dem Hauptthread weitergeben:
                handler.post {
                    result.onResponse(response)
                }
            } catch (error: IOException) {
                handler.post {
                    result.onError(
                        "Übertragung fehlgeschlagen. Bitte erneut versuchen."
                    )
                }
            }
        }

        // Einen eigenen Thread erstellen und die Aufgabe starten:
        val thread = Thread(task)
        thread.start()
    }







    // Gemeinschaftliche Meldungen vom Backend laden.
    fun loadReports(): List<MapReport>{
          // Verbindung zum Backend öffnen.
          val connection = URL(address).openConnection() as HttpURLConnection

    try {
        // GET-Anfrage und Zeitlimits festlegen
        connection.requestMethod = "GET"
        connection.setRequestProperty("Accept", "application/json")
        connection.connectTimeout = 10_000
        connection.readTimeout = 10_000

        // Ein Abruffehler darf nicht als leere Meldungsliste erscheinen
        if (connection.responseCode != HttpURLConnection.HTTP_OK) {
            throw IOException(
                "Meldungsabruf fehlgeschlagen: HTTP ${connection.responseCode}"
            )
        }

        // Antwort als UTF-8-Text lesen
        val response = connection.inputStream
            .bufferedReader(Charsets.UTF_8)
            .use { it.readText() }

        // JSON-Liste einlesen und Ergebnisliste vorbereiten
        val jsonArray = JSONArray(response)
        val reports = mutableListOf<MapReport>()

        // Jeden Eintrag der JSON-Liste durchlaufen
        for (index in 0 until jsonArray.length()) {
            val entry = jsonArray.getJSONObject(index)

            // JSON-Felder in ein Meldungsobjekt übernehmen.
            val report = MapReport(
                meldungId = entry.getString("meldungId"),
                breitengrad = entry.getDouble("breitengrad"),
                laengengrad = entry.getDouble("laengengrad"),
                zeitstempel = entry.getString("zeitstempel")
            )

            // Meldung zur Ergebnisliste hinzufügen
            reports.add(report)
        }

        return reports
    } finally {
        // Verbindung auch bei Fehlern schließen.
        connection.disconnect()
    }
    }
}
