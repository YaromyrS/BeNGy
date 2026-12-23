package io.github.yaromyrs.bengy

import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.components.PersistentStateComponent
import com.intellij.openapi.components.Service
import com.intellij.openapi.components.State
import com.intellij.openapi.components.Storage
import com.intellij.openapi.options.BoundConfigurable
import com.intellij.openapi.ui.DialogPanel
import com.intellij.ui.dsl.builder.COLUMNS_LARGE
import com.intellij.ui.dsl.builder.bindItem
import com.intellij.ui.dsl.builder.bindText
import com.intellij.ui.dsl.builder.columns
import com.intellij.ui.dsl.builder.panel
import java.nio.file.Path

/** What was set in the IDE. */
@Service(Service.Level.APP)
@State(name = "BeNGy", storages = [Storage("bengy.xml")])
class PluginSettings : PersistentStateComponent<SettingsChoice> {
    private var choice = SettingsChoice()

    override fun getState(): SettingsChoice = choice

    override fun loadState(state: SettingsChoice) {
        choice = state
    }

    /** With the installed app's settings behind the IDE's. Reads a file: not on the UI thread. */
    fun current(): Settings {
        val path = appSettingsPath(System.getProperty("os.name"), System.getenv(), Path.of(System.getProperty("user.home")))
        return resolve(choice, path?.let(::readAppSettings) ?: SettingsChoice())
    }

    companion object {
        fun getInstance(): PluginSettings = ApplicationManager.getApplication().getService(PluginSettings::class.java)
    }
}

/** Settings | Version Control | BeNGy. */
class PluginConfigurable : BoundConfigurable("BeNGy") {
    private val choice get() = PluginSettings.getInstance().state

    override fun createPanel(): DialogPanel = panel {
        val defaults = Settings()
        row("Prefixes:") {
            textField().columns(COLUMNS_LARGE).bindText({ choice.prefixes }, { choice.prefixes = it })
                .applyToComponent { emptyText.text = defaults.prefixes.joinToString() }
                .comment("Separated by commas")
        }
        row("Default prefix:") {
            textField().bindText({ choice.defaultPrefix }, { choice.defaultPrefix = it })
                .applyToComponent { emptyText.text = defaults.prefixes.first() }
        }
        row("Title format:") {
            comboBox(listOf(NOT_SET, "kebab-case", "snake_case", "PascalCase"))
                .bindItem({ choice.titleFormat.ifEmpty { NOT_SET } }, { choice.titleFormat = it?.takeIf { format -> format != NOT_SET }.orEmpty() })
        }
        row("Between prefix and ticket:") {
            textField().bindText({ choice.prefixTicketSeparator }, { choice.prefixTicketSeparator = it })
                .applyToComponent { emptyText.text = defaults.prefixTicketSeparator }
        }
        row("Between ticket and title:") {
            textField().bindText({ choice.ticketTitleSeparator }, { choice.ticketTitleSeparator = it })
                .applyToComponent { emptyText.text = defaults.ticketTitleSeparator }
        }
        row {
            comment("What you leave empty comes from the BeNGy app if it is installed, or is BeNGy's default.")
        }
    }

    private companion object {
        const val NOT_SET = "As in the BeNGy app"
    }
}
