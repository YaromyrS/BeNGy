# Ubuntu 24.04 desktop libraries: GTK 4.14 and libadwaita 1.5, the oldest
# BeNGy for Linux supports. Runs a linux-x64 publish of src/BeNGy.Linux
# headless (Xvfb) for tools/linux/smoke.sh. See tools/linux/run-smoke.ps1.
FROM ubuntu:24.04

RUN apt-get update \
 && DEBIAN_FRONTEND=noninteractive apt-get install -y --no-install-recommends \
      libgtk-4-1 libadwaita-1-0 libicu74 adwaita-icon-theme \
      fonts-noto-core fonts-noto-cjk fonts-dejavu-core \
      xvfb xauth x11-utils xdotool xclip imagemagick dbus \
 && rm -rf /var/lib/apt/lists/*

WORKDIR /app
