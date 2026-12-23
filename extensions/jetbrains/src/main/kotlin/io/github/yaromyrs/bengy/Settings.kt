package io.github.yaromyrs.bengy

import com.google.gson.JsonObject
import com.google.gson.JsonParseException
import com.google.gson.JsonParser
import java.io.IOException
import java.nio.file.Files
import java.nio.file.Path

/** What names are made with. The defaults are the app's (PreferenceKeys in src/BeNGy.Core). */
data class Settings(
    /** The default prefix is the first one. */
    val prefixes: List<String> = listOf("feature", "bugfix", "hotfix", "release", "task"),
    val titleFormat: String = "kebab-case",
    val prefixTicketSeparator: String = "/",
    val ticketTitleSeparator: String = "_",
)

/** Settings of the IDE or of the app. What is empty isn't set there. */
data class SettingsChoice(
    /** Comma-joined, as the app keeps them. */
    var prefixes: String = "",
    var defaultPrefix: String = "",
    var titleFormat: String = "",
    var prefixTicketSeparator: String = "",
    var ticketTitleSeparator: String = "",
)

fun resolve(own: SettingsChoice, app: SettingsChoice): Settings {
    val defaults = Settings()
    fun choose(default: String, value: (SettingsChoice) -> String) =
        value(own).trim().ifEmpty { value(app) }.ifEmpty { default }

    val prefixes = listOf(own.prefixes, app.prefixes)
        .map { list -> list.split(',').map(String::trim).filter(String::isNotEmpty) }
        .firstOrNull { it.isNotEmpty() } ?: defaults.prefixes
    return Settings(
        prefixes = (listOf(choose(defaults.prefixes.first()) { it.defaultPrefix }) + prefixes).distinct(),
        titleFormat = choose(defaults.titleFormat) { it.titleFormat },
        prefixTicketSeparator = choose(defaults.prefixTicketSeparator) { it.prefixTicketSeparator },
        ticketTitleSeparator = choose(defaults.ticketTitleSeparator) { it.ticketTitleSeparator },
    )
}

/**
 * Where the installed app keeps its settings, like SettingsFile in src/BeNGy.Core.
 * The Microsoft Store version has them inside its package, out of reach.
 */
fun appSettingsPath(system: String, environment: Map<String, String>, home: Path): Path? = when {
    system.startsWith("Windows") -> environment["LOCALAPPDATA"]
        ?.let { Path.of(it, "YaromyrS", "YaromyrS.BeNGy", "Settings", "preferences.dat") }
    system.startsWith("Mac") -> home.resolve("Library/Application Support/BeNGy/settings.json")
    else -> (environment["XDG_CONFIG_HOME"]?.let(Path::of)?.takeIf(Path::isAbsolute) ?: home.resolve(".config"))
        .resolve("bengy/settings.json")
}

/** Nothing set for a missing or damaged file. */
fun readAppSettings(path: Path): SettingsChoice {
    val file = try {
        JsonParser.parseString(Files.readString(path)) as? JsonObject
    } catch (_: IOException) {
        null   // no app
    } catch (_: JsonParseException) {
        null   // its file is being written
    } ?: return SettingsChoice()

    // MAUI on Windows groups the values by store; the default one has no name.
    val values = (if (file.has("")) file.get("") else file) as? JsonObject ?: return SettingsChoice()
    fun text(key: String) = values.get(key)?.takeIf { it.isJsonPrimitive && it.asJsonPrimitive.isString }?.asString.orEmpty()
    return SettingsChoice(
        prefixes = text("branch_prefixes"),
        defaultPrefix = text("default_prefix"),
        titleFormat = text("title_format"),
        prefixTicketSeparator = text("prefix_ticket_separator"),
        ticketTitleSeparator = text("ticket_title_separator"),
    )
}
