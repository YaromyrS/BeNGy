package io.github.yaromyrs.bengy

/**
 * BeNGy's naming rules: BranchNameGenerator, StringTransformers and GitValidator of
 * src/BeNGy.Core once more, so that the plugin needs nothing installed.
 * tests/naming-examples.json holds all of them to the same names.
 */
fun branchName(prefix: String, ticket: String, title: String, settings: Settings): String {
    val hasTicket = !isBlank(ticket)
    if (!hasTicket && isBlank(title)) return ""

    val formatted = transformTitle(title, settings.titleFormat)
    return buildString {
        append(prefix)
        if (hasTicket) append(settings.prefixTicketSeparator).append(ticket)
        // Whatever directly follows the prefix gets the prefix separator.
        if (formatted.isNotEmpty()) {
            append(if (hasTicket) settings.ticketTitleSeparator else settings.prefixTicketSeparator).append(formatted)
        }
    }
}

/** Why git would refuse the name; empty when it wouldn't. */
fun problemsWith(name: String): List<String> {
    if (isBlank(name)) return listOf("Branch name cannot be empty")

    return buildList {
        val invalid = listOf(' ', '~', '^', ':', '?', '*', '[', '\\').filter { it in name }
        if (invalid.isNotEmpty()) add("Invalid characters: " + invalid.joinToString { if (it == ' ') "space" else "'$it'" })
        if (".." in name) add("Cannot contain consecutive dots (..)")
        if ("@{" in name) add("Cannot contain @{ sequence")
        // Every part between slashes counts: ".NET upgrade" would make "feature/.net-upgrade".
        if (name.startsWith('.') || "/." in name || name.endsWith('.')) add("Cannot start or end with a dot")
        if (name.startsWith('/') || name.endsWith('/')) add("Cannot start or end with a slash")
        if ("//" in name) add("Cannot contain consecutive slashes")
        if (name.endsWith(".lock") || ".lock/" in name) add("Cannot end with .lock")
    }
}

// What .NET calls white space.
private const val SPACE = """\t-\r\x{85}\p{Z}"""
private val edges = Regex("^[$SPACE]+|[$SPACE]+$")
private val kebabBreaks = Regex("[${SPACE}_]+")
private val snakeBreaks = Regex("[$SPACE\\-]+")
private val wordBreaks = Regex("[${SPACE}_\\-]+")
private val camelCase = Regex("([a-z])([A-Z])")

private fun trim(text: String) = edges.replace(text, "")

private fun isBlank(text: String) = trim(text).isEmpty()

private fun transformTitle(title: String, format: String): String {
    val text = trim(title)
    return when (format) {
        "snake_case" -> lower(camelCase.replace(snakeBreaks.replace(text, "_"), "$1_$2"))
        "PascalCase" -> text.split(wordBreaks).joinToString("") { upper(it.take(1)) + lower(it.drop(1)) }
        else -> lower(camelCase.replace(kebabBreaks.replace(text, "-"), "$1-$2"))
    }
}

// .NET's invariant culture changes one character into one character, whatever
// stands around it, and leaves the Turkish dotted and dotless i alone.
private fun lower(text: String) = mapCharacters(text) { if (it == 'İ'.code) it else Character.toLowerCase(it) }

private fun upper(text: String) = mapCharacters(text) { if (it == 'ı'.code) it else Character.toUpperCase(it) }

private fun mapCharacters(text: String, change: (Int) -> Int): String =
    buildString { text.codePoints().forEach { appendCodePoint(change(it)) } }
