# Chạy website (ASP.NET MVC 5) trên Mac bằng Mono. Trên Windows dùng Visual Studio / IIS Express, không cần file này.
FROM mono:6.12

# Debian của image này đã chuyển sang kho lưu trữ
RUN sed -i 's|deb.debian.org|archive.debian.org|g; s|security.debian.org/debian-security|archive.debian.org/debian-security|g; s|security.debian.org|archive.debian.org|g; /-updates/d' /etc/apt/sources.list \
 && (apt-get -o Acquire::Check-Valid-Until=false update || true) \
 && apt-get install -y --no-install-recommends mono-xsp4 curl \
 && which xsp4 curl

# Tải gói NuGet trước để lần build sau không phải tải lại
WORKDIR /build
COPY WebTraSua.sln ./
COPY WebTraSua/packages.config WebTraSua/
RUN nuget restore WebTraSua/packages.config -PackagesDirectory packages

COPY . .
RUN msbuild WebTraSua.sln /p:Configuration=Debug /p:DebugType=none /p:DebugSymbols=false /v:minimal \
 && test -f WebTraSua/bin/WebTraSua.dll \
 && cp -r WebTraSua /site && rm -rf /site/obj

# Chỉ sửa bản sao Web.config trong container: trỏ tới SQL Server của Docker, bỏ phần Mono không hỗ trợ
WORKDIR /site
RUN perl -0pi -e 's|connectionString="[^"]*"|connectionString="Data Source=db;Initial Catalog=QuanLiTraSua;User ID=sa;Password=TraMay_Local_2026;Encrypt=False"|g; s|<system\.codedom>.*?</system\.codedom>||s' Web.config \
 && rm -f bin/Microsoft.Web.Infrastructure.dll && ln -s bin Bin

EXPOSE 64335
CMD ["xsp4", "--nonstop", "--address", "0.0.0.0", "--port", "64335", "--root", "/site"]
