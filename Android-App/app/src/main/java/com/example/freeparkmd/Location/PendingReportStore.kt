package com.example.freeparkmd.location

import android.content.Context
import org.json.JSONObject

class PendingReportStore(context: Context) {

    private val preferences = context.applicationContext.getSharedPreferences(
        "pending_report",
        Context.MODE_PRIVATE
    )

    // Eine offene Meldung speichern:
    fun save(report: ParkingReport) {
        val json = JSONObject()
        json.put("meldungId", report.meldungId)
        json.put("installationId", report.installationId)
        json.put("breitengrad", report.breitengrad)
        json.put("laengengrad", report.laengengrad)

        val editor = preferences.edit()
        editor.putString("report", json.toString())
        editor.apply()
    }

    // Die gespeicherte Meldung laden:
    fun load(): ParkingReport? {
        val text = preferences.getString("report", null)

        if (text == null) {
            return null
        }

        val json = JSONObject(text)

        return ParkingReport(
            json.getString("meldungId"),
            json.getString("installationId"),
            json.getDouble("breitengrad"),
            json.getDouble("laengengrad")
        )
    }

    // Eine erledigte Meldung entfernen:
    fun clear() {
        val editor = preferences.edit()
        editor.remove("report")
        editor.apply()
    }
}