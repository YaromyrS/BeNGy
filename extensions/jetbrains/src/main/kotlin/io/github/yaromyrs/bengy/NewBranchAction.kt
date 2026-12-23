package io.github.yaromyrs.bengy

import com.intellij.openapi.actionSystem.ActionUpdateThread
import com.intellij.openapi.actionSystem.AnActionEvent
import com.intellij.openapi.progress.ProgressManager
import com.intellij.openapi.project.DumbAwareAction
import com.intellij.util.concurrency.annotations.RequiresEdt
import git4idea.branch.GitBranchUtil
import git4idea.branch.GitBrancher
import git4idea.repo.GitRepositoryManager

/** Git | New Branch with BeNGy: asks for the name, then the IDE creates the branch and switches to it. */
class NewBranchAction : DumbAwareAction() {
    override fun getActionUpdateThread() = ActionUpdateThread.BGT

    override fun update(event: AnActionEvent) {
        val project = event.project
        event.presentation.isEnabledAndVisible =
            project != null && GitRepositoryManager.getInstance(project).repositories.isNotEmpty()
    }

    @RequiresEdt
    override fun actionPerformed(event: AnActionEvent) {
        val project = event.project ?: return
        val current = GitBranchUtil.guessWidgetRepository(project, event.dataContext)
        val repositories = GitRepositoryManager.getInstance(project).repositories.sortedByDescending { it == current }
        if (repositories.isEmpty()) return

        val settings = ProgressManager.getInstance().runProcessWithProgressSynchronously<Settings, RuntimeException>(
            { PluginSettings.getInstance().current() }, "Reading BeNGy's Settings", false, project,
        )
        val dialog = NewBranchDialog(project, settings, repositories)
        if (dialog.showAndGet()) {
            GitBrancher.getInstance(project).checkoutNewBranch(dialog.branch, listOf(dialog.repository))
        }
    }
}
