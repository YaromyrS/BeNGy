#!/usr/bin/env bash
# Makes the Linux downloads from a published app:
#
#   dotnet publish src/BeNGy.Linux -c Release -r linux-x64 --self-contained -o artifacts/linux-x64
#   bash installer/linux/build-packages.sh x64 artifacts/linux-x64 artifacts/packages
#
#   BeNGy-<arch>.deb             Ubuntu 24.04, Debian 13 and newer
#   BeNGy-<arch>.rpm             Fedora, openSUSE Tumbleweed
#   BeNGy-linux-<arch>.tar.gz    any distribution; install.sh inside
#
# Sites link to releases/latest/download/<name>, so these names must not change.
# Needs dpkg-deb and rpmbuild (on Ubuntu: apt install rpm).
set -euo pipefail

arch=$1; publish=$(realpath "$2"); mkdir -p "$3"; out=$(realpath "$3")
case $arch in
    x64)   deb_arch=amd64; rpm_arch=x86_64 ;;
    arm64) deb_arch=arm64; rpm_arch=aarch64 ;;
    *) echo "Unknown architecture: $arch (x64 or arm64)" >&2; exit 2 ;;
esac

here=$(cd "$(dirname "$0")" && pwd)
repo=$(cd "$here/../.." && pwd)
id=io.github.yaromyrs.BeNGy
version=$(sed -n 's:.*<ApplicationDisplayVersion>\(.*\)</ApplicationDisplayVersion>.*:\1:p' "$repo/src/BeNGy/BeNGy.csproj")
[ -n "$version" ] || { echo "No ApplicationDisplayVersion in BeNGy.csproj" >&2; exit 1; }
# The commit's date everywhere, so one commit always gives the same packages.
SOURCE_DATE_EPOCH=$(git -C "$repo" log -1 --format=%ct); export SOURCE_DATE_EPOCH

work=$(mktemp -d); trap 'rm -rf "$work"' EXIT

# -- tar.gz: also what the packages are made from ------------------------------
tree=$work/bengy
mkdir -p "$tree/share"
cp -R "$publish" "$tree/app"
find "$tree/app" -name '*.pdb' -delete
cp "$here/$id.desktop" "$here/$id.svg" "$tree/share/"
sed "s/@VERSION@/$version/; s/@DATE@/$(date -u -d "@$SOURCE_DATE_EPOCH" +%F)/" "$here/$id.metainfo.xml" > "$tree/share/$id.metainfo.xml"
cp "$repo/LICENSE" "$tree/"
install -m 755 "$here/install.sh" "$tree/install.sh"
chmod -R u=rwX,go=rX "$tree"; chmod 755 "$tree/app/bengy"
tar -C "$work" --sort=name --owner=0 --group=0 --numeric-owner --mtime="@$SOURCE_DATE_EPOCH" -cf - bengy | gzip -9n > "$out/BeNGy-linux-$arch.tar.gz"

stage=$work/stage
DESTDIR=$stage PREFIX=/usr sh "$tree/install.sh"

# -- deb -----------------------------------------------------------------------
deb=$work/deb
cp -a "$stage" "$deb"
mkdir "$deb/DEBIAN"
# ICU's package name carries its version: the one the system has is fine.
cat > "$deb/DEBIAN/control" <<CONTROL
Package: bengy
Version: $version
Architecture: $deb_arch
Maintainer: YaromyrS <YaromyrS@users.noreply.github.com>
Installed-Size: $(du -sk "$stage" | cut -f1)
Depends: libc6 (>= 2.31), libgcc-s1, libstdc++6, libgtk-4-1 (>= 4.14), libadwaita-1-0 (>= 1.5), libicu74 | libicu76 | libicu77 | libicu78 | libicu79 | libicu80
Recommends: git
Section: devel
Priority: optional
Homepage: https://getbengy.vercel.app
Description: Git branch names from a ticket and a title
 BeNGy turns a ticket number and a title into a git branch name in your
 team's format and copies it. The bengy command prints the same names in a
 terminal, creates the branch, or runs as "git bengy".
CONTROL
# xz: Debian and Ubuntu disagree on zstd, both read this.
dpkg-deb --root-owner-group -Zxz --build "$deb" "$out/BeNGy-$arch.deb"

# -- rpm -----------------------------------------------------------------------
# Library names instead of package names where Fedora and openSUSE differ.
cat > "$work/bengy.spec" <<'SPEC'
%global debug_package %{nil}
%global _build_id_links none
%global __os_install_post %{nil}
%global _binary_payload w6.xzdio
Name: bengy
Version: %{bengy_version}
Release: 1
Summary: Git branch names from a ticket and a title
License: MIT
URL: https://getbengy.vercel.app
AutoReqProv: no
Requires: libgtk-4.so.1()(64bit)
Requires: libadwaita-1.so.0()(64bit)
Requires: libstdc++.so.6()(64bit)
Requires: (libicu or libicu74 or libicu75 or libicu76 or libicu77 or libicu78 or libicu79 or libicu80)
Recommends: git-core

%description
BeNGy turns a ticket number and a title into a git branch name in your
team's format and copies it. The bengy command prints the same names in a
terminal, creates the branch, or runs as "git bengy".

%install
cp -a %{bengy_stage}/. %{buildroot}

%files
/usr/lib/bengy
/usr/bin/bengy
/usr/bin/git-bengy
/usr/share/applications/io.github.yaromyrs.BeNGy.desktop
/usr/share/icons/hicolor/scalable/apps/io.github.yaromyrs.BeNGy.svg
/usr/share/metainfo/io.github.yaromyrs.BeNGy.metainfo.xml
/usr/share/doc/bengy
SPEC
rpmbuild -bb --quiet --target "$rpm_arch" \
    -D "_topdir $work/rpm" -D "_rpmdir $work/rpms" -D "bengy_version $version" -D "bengy_stage $stage" \
    -D "use_source_date_epoch_as_buildtime 1" -D "clamp_mtime_to_source_date_epoch 1" "$work/bengy.spec"
cp "$work/rpms/$rpm_arch/bengy-$version-1.$rpm_arch.rpm" "$out/BeNGy-$arch.rpm"

ls -l "$out"
