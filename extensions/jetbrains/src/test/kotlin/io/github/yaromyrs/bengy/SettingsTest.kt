package io.github.yaromyrs.bengy

import org.junit.Assert.assertEquals
import org.junit.Assert.assertNull
import org.junit.Rule
import org.junit.Test
import org.junit.rules.TemporaryFolder
import java.nio.file.Files
import java.nio.file.Path

class SettingsTest {
    @get:Rule
    val folder = TemporaryFolder()

    private fun file(content: String): Path = folder.newFile().toPath().also { Files.writeString(it, content) }

    @Test
    fun `reads the Linux and Mac file`() = assertEquals(
        SettingsChoice(defaultPrefix = "task", titleFormat = "snake_case", prefixes = "feature,task"),
        readAppSettings(file("""{ "default_prefix": "task", "title_format": "snake_case", "branch_prefixes": "feature,task", "start_minimized": true }""")),
    )

    @Test
    fun `reads the Windows file, where MAUI groups the values by store`() = assertEquals(
        SettingsChoice(prefixTicketSeparator = "_", ticketTitleSeparator = "/"),
        readAppSettings(file("""{"":{"prefix_ticket_separator":"_","ticket_title_separator":"/","hotkey_key":"66"}}""")),
    )

    @Test
    fun `a missing or damaged file says nothing`() {
        assertEquals(SettingsChoice(), readAppSettings(folder.root.toPath().resolve("none.json")))
        for (content in listOf("", "{ broken", "[]", "null", """{ "default_prefix": 5, "title_format": null }""", """{ "": "text" }"""))
            assertEquals(content, SettingsChoice(), readAppSettings(file(content)))
    }

    @Test
    fun `the IDE's own settings come first, then the app's, then the defaults`() = assertEquals(
        Settings(listOf("spike", "feature", "task"), "snake_case", "/", "-"),
        resolve(
            own = SettingsChoice(defaultPrefix = "spike", ticketTitleSeparator = "-", titleFormat = ""),
            app = SettingsChoice(defaultPrefix = "task", prefixes = "feature, task,,feature", titleFormat = "snake_case"),
        ),
    )

    @Test
    fun `nothing set gives the app's defaults`() = assertEquals(
        Settings(listOf("feature", "bugfix", "hotfix", "release", "task"), "kebab-case", "/", "_"),
        resolve(SettingsChoice(), SettingsChoice()),
    )

    @Test
    fun `finds the file where each system's app keeps it`() {
        val home = Path.of("home")
        assertEquals(
            Path.of("local", "YaromyrS", "YaromyrS.BeNGy", "Settings", "preferences.dat"),
            appSettingsPath("Windows 11", mapOf("LOCALAPPDATA" to "local"), home),
        )
        assertNull(appSettingsPath("Windows 11", emptyMap(), home))
        assertEquals(
            home.resolve("Library").resolve("Application Support").resolve("BeNGy").resolve("settings.json"),
            appSettingsPath("Mac OS X", emptyMap(), home),
        )
        assertEquals(home.resolve(".config").resolve("bengy").resolve("settings.json"), appSettingsPath("Linux", emptyMap(), home))
        assertEquals(
            home.resolve(".config").resolve("bengy").resolve("settings.json"),
            appSettingsPath("Linux", mapOf("XDG_CONFIG_HOME" to "relative"), home),
        )
        val absolute = Path.of("").toAbsolutePath()
        assertEquals(
            absolute.resolve("bengy").resolve("settings.json"),
            appSettingsPath("Linux", mapOf("XDG_CONFIG_HOME" to absolute.toString()), home),
        )
    }
}
