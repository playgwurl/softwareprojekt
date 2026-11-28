package com.example.freeparkmd.location

/*
Werte die Backend für eine Meldung benötigt
*/
class ParkingReport(
    val meldungId: String,
    val installationId: String,
    val breitengrad: Double,
    val laengengrad: Double
)