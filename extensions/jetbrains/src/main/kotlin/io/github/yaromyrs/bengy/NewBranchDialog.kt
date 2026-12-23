package io.github.yaromyrs.bengy

import com.intellij.openapi.project.Project
import com.intellij.openapi.ui.ComboBox
import com.intellij.openapi.ui.DialogWrapper
import com.intellij.ui.DocumentAdapter
import com.intellij.ui.components.JBLabel
import com.intellij.ui.components.JBTextField
import com.intellij.ui.dsl.builder.AlignX
import com.intellij.ui.dsl.builder.panel
import com.intellij.ui.dsl.listCellRenderer.textListCellRenderer
import com.intellij.util.ui.JBFont
import com.intellij.util.ui.NamedColorUtil
import git4idea.repo.GitRepository
import java.awt.Font
import javax.swing.JComponent
import javax.swing.JTextField
import javax.swing.event.DocumentEvent

/** Prefix, ticket and title; below them the name, or why it can't be one. */
class NewBranchDialog(
    project: Project,
    private val settings: Settings,
    private val repositories: List<GitRepository>,
) : DialogWrapper(project) {
    internal val repositoryBox = ComboBox(repositories.toTypedArray()).apply {
        renderer = textListCellRenderer("") { it.root.name }
    }
    internal val prefixBox = ComboBox(settings.prefixes.toTypedArray())
    internal val ticketField = JBTextField().apply { emptyText.text = "PROJ-123" }
    internal val titleField = JBTextField(36).apply { emptyText.text = "Add user login" }
    internal val nameField = JTextField().apply {
        isEditable = false
        font = JBFont.create(Font(Font.MONOSPACED, Font.PLAIN, font.size))
    }

    // DialogWrapper's own error text would only show while the pointer is over the name.
    internal val problemLabel = JBLabel().apply { foreground = NamedColorUtil.getErrorForeground() }

    val repository: GitRepository get() = repositoryBox.item
    val branch: String get() = branchName(prefixBox.item, ticketField.text.trim(), titleField.text, settings)

    init {
        title = "New Branch with BeNGy"
        setOKButtonText("Create Branch")
        for (box in listOf(repositoryBox, prefixBox)) box.addActionListener { showName() }
        for (field in listOf(ticketField, titleField)) field.document.addDocumentListener(object : DocumentAdapter() {
            override fun textChanged(event: DocumentEvent) = showName()
        })
        init()
        showName()
    }

    override fun createCenterPanel(): JComponent = panel {
        if (repositories.size > 1) row("Repository:") { cell(repositoryBox).align(AlignX.FILL) }
        row("Prefix:") { cell(prefixBox) }
        row("Ticket:") { cell(ticketField).align(AlignX.FILL) }
        row("Title:") { cell(titleField).align(AlignX.FILL) }
        row("Branch:") { cell(nameField).align(AlignX.FILL) }
        row("") { cell(problemLabel).align(AlignX.FILL) }
    }

    override fun getPreferredFocusedComponent(): JComponent = ticketField

    override fun getDimensionServiceKey() = "BeNGy.NewBranch"

    private fun showName() {
        // Nothing typed yet is no mistake to point at, but there is nothing to create either.
        val problem = if (branch.isEmpty()) null else problemWith(branch)
        nameField.text = branch
        problemLabel.text = problem ?: " " // keeps the row's height
        isOKActionEnabled = branch.isNotEmpty() && problem == null
    }

    private fun problemWith(name: String): String? = problemsWith(name).joinToString("; ").ifEmpty {
        if (repository.branches.findLocalBranch(name) != null) "This branch already exists" else null
    }
}
