package com.example.freeparkmd.location

import org.json.JSONObject
import java.net.HttpURLConnection
import java.net.URL

import android.os.Handler
import android.os.Looper
import java.io.IOException

class ParkingReportApi {

    // Adresse für den Android-Emulator:
    private val address = "http://10.0.2.2:5244/api/meldungen" //10.0.2.2 erreicht den Computer

    /*
    Die Funktion gibt eine HTTP-Statusnummer zurück, bsw. 201 für eine neu gespeicherte Meldung. 
    Bei einem Verbindungsfehler entsteht eine Ausnahme, die wir beim Aufruf behandeln werden.
     */
    fun sendReport(report: ParkingReport): Int {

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

            // Den HTTP-Status an den aufrufenden Code zurückgeben:
            return connection.responseCode
        }
        finally {
            // Verbindung auch bei einem Fehler freigeben:
            connection.disconnect()
        }

    }

    // Beschreibt, wie wir das Übertragungsergebnis weitergeben:
    interface SendResult {
        fun onResponse(status: Int)
        fun onError(message: String)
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
                val status = sendReport(report) // Meldung senden

                // Den Block in 'handler.post{}' in die Warteschlange des Hauptthreads packen und
                // Ergebnis auf dem Hauptthread weitergeben:
                handler.post {
                    result.onResponse(status)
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

}