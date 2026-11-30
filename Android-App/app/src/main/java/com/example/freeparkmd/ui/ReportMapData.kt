package com.example.freeparkmd.ui

import com.example.freeparkmd.model.MapReport
import org.json.JSONArray
import org.json.JSONObject

// Meldungen in das Datenformat der Karte umwandeln.
fun reportsToGeoJson(reports: List<MapReport>): String {
    val features = JSONArray()

    for (report in reports) {
        // GeoJSON erwartet Längengrad vor Breitengrad.
        val coordinates = JSONArray()
            .put(report.laengengrad)
            .put(report.breitengrad)

        // Position als geografischen Punkt beschreiben.
        val geometry = JSONObject()
            .put("type", "Point")
            .put("coordinates", coordinates)

        // Punkt mit der ID unserer Meldung verknüpfen.
        val feature = JSONObject()
            .put("type", "Feature")
            .put("id", report.meldungId)
            .put("geometry", geometry)
            .put("properties", JSONObject())

        features.put(feature)
    }

    // Alle Punkte als gemeinsame Sammlung zurückgeben.
    return JSONObject()
        .put("type", "FeatureCollection")
        .put("features", features)
        .toString()
}