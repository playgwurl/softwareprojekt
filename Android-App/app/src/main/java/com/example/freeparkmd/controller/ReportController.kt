package com.example.freeparkmd.controller

import androidx.compose.runtime.getValue
import androidx.compose.runtime.mutableStateOf
import androidx.compose.runtime.setValue
import com.example.freeparkmd.location.ParkingReportApi
import com.example.freeparkmd.model.MapReport

import com.example.freeparkmd.location.CurrentLocationProvider
import com.example.freeparkmd.location.InstallationIdProvider
import com.example.freeparkmd.location.PendingReportStore


class ReportController(
    private val api: ParkingReportApi,
    private val locationProvider: CurrentLocationProvider,
    private val idProvider: InstallationIdProvider,
    private val reportStore: PendingReportStore
) {
    // Aktuell geladene Meldungen.
    var reports by mutableStateOf<List<MapReport>>(emptyList())
        private set

    // Ladezustand und letzter Abruffehler.
    var isLoading by mutableStateOf(false)
        private set

    var errorMessage by mutableStateOf<String?>(null)
        private set

    // Kennzeichnet den aktuell gültigen Abruf
    private var requestVersion = 0

    fun loadReports() {
        // Parallele Abrufe verhindern.
        if (isLoading) return

        isLoading = true
        errorMessage = null
        val currentVersion = ++requestVersion

        api.loadInBackground(object : ParkingReportApi.LoadResult {
            override fun onSuccess(reports: List<MapReport>) {
                // Ergebnisse ungültig gewordener Abrufe ignorieren.
                if (currentVersion != requestVersion) return

                this@ReportController.reports = reports
                isLoading = false
            }

            override fun onError(message: String) {
                if (currentVersion != requestVersion) return

                // Vorhandene Meldungen bei Fehlern behalten
                errorMessage = message
                isLoading = false
            }
        })
    }

    // Ausstehende Ergebnisse beim Verlassen der Ansicht verwerfen
    fun invalidatePendingLoad() {
        requestVersion++
        isLoading = false
    }
}
