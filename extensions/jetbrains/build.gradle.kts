import org.jetbrains.intellij.platform.gradle.IntelliJPlatformType
import org.jetbrains.intellij.platform.gradle.TestFrameworkType
import org.jetbrains.kotlin.gradle.dsl.JvmTarget

plugins {
    id("org.jetbrains.kotlin.jvm")
    id("org.jetbrains.intellij.platform")
}

group = "io.github.yaromyrs"
version = "0.1.0"

dependencies {
    testImplementation("junit:junit:4.13.2")
    intellijPlatform {
        // The oldest supported IDE; the newest ones are checked by verifyPlugin.
        intellijIdeaCommunity("2025.2")
        bundledPlugin("Git4Idea")
        testFramework(TestFrameworkType.Platform)
    }
}

kotlin {
    compilerOptions { jvmTarget = JvmTarget.JVM_21 }
}

java {
    sourceCompatibility = JavaVersion.VERSION_21
    targetCompatibility = JavaVersion.VERSION_21
}

intellijPlatform {
    pluginConfiguration {
        ideaVersion {
            sinceBuild = "252"
            untilBuild = provider { null }
        }
        changeNotes = "The first version: New Branch with BeNGy, and its settings."
    }
    pluginVerification {
        ides {
            create(IntelliJPlatformType.IntellijIdea, "2026.3.2")
            create(IntelliJPlatformType.Rider, "2026.3.2")
        }
    }
}

tasks.test {
    // The examples every version of the naming rules is held to.
    systemProperty("bengy.examples", rootDir.resolve("../../tests").canonicalPath)
    inputs.file("../../tests/naming-examples.json")
}
