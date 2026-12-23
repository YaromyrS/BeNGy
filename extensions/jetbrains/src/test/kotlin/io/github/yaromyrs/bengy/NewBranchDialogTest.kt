package io.github.yaromyrs.bengy

import com.intellij.openapi.application.ApplicationManager
import com.intellij.openapi.util.Disposer
import com.intellij.openapi.vcs.ProjectLevelVcsManager
import com.intellij.openapi.vcs.VcsDirectoryMapping
import com.intellij.openapi.vfs.LocalFileSystem
import com.intellij.testFramework.HeavyPlatformTestCase
import com.intellij.testFramework.PlatformTestUtil
import git4idea.branch.GitBrancher
import git4idea.repo.GitRepository
import git4idea.repo.GitRepositoryManager
import java.nio.file.Files
import java.nio.file.Path

/** The window and the branch it makes, in the IDE's own test environment with a real repository. */
class NewBranchDialogTest : HeavyPlatformTestCase() {
    private lateinit var root: Path
    private lateinit var repository: GitRepository

    override fun setUp() {
        super.setUp()
        root = Files.createDirectories(Path.of(project.basePath!!))
        git("init", "-q", "-b", "main")
        git("-c", "user.name=test", "-c", "user.email=test@example.com", "commit", "-q", "--allow-empty", "-m", "first")
        git("branch", "feature/taken")
        val folder = LocalFileSystem.getInstance().refreshAndFindFileByNioFile(root)!!
        ProjectLevelVcsManager.getInstance(project).setDirectoryMappings(listOf(VcsDirectoryMapping(root.toString(), "Git")))
        val manager = GitRepositoryManager.getInstance(project)
        repository = PlatformTestUtil.waitForFuture(
            ApplicationManager.getApplication().executeOnPooledThread<GitRepository> {
                manager.updateAllRepositories()
                manager.getRepositoryForRoot(folder)!!.also { it.update() }
            }, 30_000,
        )
    }

    fun `test the button waits for a name git takes`() {
        val dialog = NewBranchDialog(project, Settings(), listOf(repository))
        try {
            assertFalse("nothing typed", dialog.isOKActionEnabled)
            assertEquals("", dialog.problemLabel.text.trim())

            dialog.ticketField.text = "PROJ-1"
            dialog.titleField.text = "Why?"
            assertEquals("feature/PROJ-1_why?", dialog.nameField.text)
            assertFalse("git refuses a question mark", dialog.isOKActionEnabled)
            assertEquals("Invalid characters: '?'", dialog.problemLabel.text)

            dialog.titleField.text = "Why"
            dialog.prefixBox.selectedItem = "bugfix"
            assertEquals("bugfix/PROJ-1_why", dialog.nameField.text)
            assertTrue(dialog.isOKActionEnabled)
            assertEquals("", dialog.problemLabel.text.trim())

            dialog.prefixBox.selectedItem = "feature"
            dialog.ticketField.text = ""
            dialog.titleField.text = "taken"
            assertFalse("the branch exists", dialog.isOKActionEnabled)
            assertEquals("This branch already exists", dialog.problemLabel.text)
        } finally {
            Disposer.dispose(dialog.disposable)
        }
    }

    fun `test the branch is created and checked out`() {
        GitBrancher.getInstance(project).checkoutNewBranch("feature/PROJ-1_add-login", listOf(repository))

        PlatformTestUtil.waitWithEventsDispatching(
            "the branch was not checked out",
            { Files.readString(root.resolve(".git/HEAD")).trim() == "ref: refs/heads/feature/PROJ-1_add-login" }, 30,
        )
    }

    private fun git(vararg arguments: String) {
        val process = ProcessBuilder(listOf("git", *arguments)).directory(root.toFile()).inheritIO().start()
        assertEquals("git ${arguments.joinToString(" ")}", 0, process.waitFor())
    }
}
