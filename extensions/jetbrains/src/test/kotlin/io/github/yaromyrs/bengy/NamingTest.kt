package io.github.yaromyrs.bengy

import com.google.gson.Gson
import org.junit.Assert.assertEquals
import org.junit.Assert.assertTrue
import org.junit.Test
import java.nio.file.Files
import java.nio.file.Path

/** The app's own tests read the same file (tests/BeNGy.Tests/NamingExamplesTests.cs). */
class NamingTest {
    private class Example(
        val prefix: String?, val ticket: String, val title: String, val format: String?,
        val prefixTicketSeparator: String?, val ticketTitleSeparator: String?,
        val name: String, val problems: List<String>?,
    )

    @Test
    fun `gives the names the app gives`() {
        val file = Path.of(System.getProperty("bengy.examples"), "naming-examples.json")
        val examples = Gson().fromJson(Files.readString(file), Array<Example>::class.java)
        assertTrue("there are examples", examples.size > 30)

        for (example in examples) {
            val name = branchName(
                example.prefix ?: "feature", example.ticket, example.title,
                Settings(
                    titleFormat = example.format ?: "kebab-case",
                    prefixTicketSeparator = example.prefixTicketSeparator ?: "/",
                    ticketTitleSeparator = example.ticketTitleSeparator ?: "_",
                ),
            )
            assertEquals("${example.ticket} | ${example.title}", example.name, name)
            assertEquals(example.name, example.problems.orEmpty(), problemsWith(name))
        }
    }
}
