package com.example.freeparkmd.location

import android.content.Context
import java.util.UUID


/*
erzwugt einen lokalen Speicher für kleine Einstellungen
*/
class InstallationIdProvider(context: Context) {
    
    // Lokaler Speicher:
    private val preferences = context.applicationContext.getSharedPreferences(
        "installation", Context.MODE_PRIVATE
    )

    fun getInstallationId(): String {

        // Nach einer bereits gespeicherten ID suchen:
        val savedId = preferences.getString("installation_id", null)
        if (savedId != null) return savedId

        // Beim ersten Mal eine neue zufällige Id erstellen:
        val newId = UUID.randomUUID().toString()

        // newId speichern:
        val editId = preferences.edit()
        editId.putString("installation_id", newId)
        editId.apply()

        return newId
    }
}