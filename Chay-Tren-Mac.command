#!/bin/bash
# Nhấn đúp để chạy website trên Mac. Chỉ cần cài sẵn Docker Desktop.
cd "$(dirname "$0")" || exit 1
export PATH="$PATH:/usr/local/bin:/opt/homebrew/bin:$HOME/.docker/bin:/Applications/Docker.app/Contents/Resources/bin"
URL="http://localhost:64335"

dc() { docker compose -f docker/docker-compose.yml "$@"; }
# Docker bị treo thì lệnh docker chờ mãi, nên giới hạn 5 giây
docker_san_sang() { perl -e 'alarm 5; exec @ARGV' docker info >/dev/null 2>&1; }
loi() {
    echo
    echo "[!] $1"
    read -r -p "Nhấn Enter để đóng..."
    exit 1
}

echo "====================================="
echo " WEBSITE BÁN TRÀ SỮA - Chạy trên Mac"
echo "====================================="

if ! command -v docker >/dev/null; then
    open "https://www.docker.com/products/docker-desktop/"
    loi "Máy chưa có Docker Desktop. Hãy cài từ trang vừa mở, mở Docker một lần, rồi chạy lại file này."
fi

echo "[1/3] Kiểm tra Docker..."
if ! docker_san_sang; then
    echo "      Đang mở Docker Desktop, chờ tối đa 3 phút..."
    open -g -a Docker || loi "Không mở được Docker Desktop. Hãy mở bằng tay rồi chạy lại."
    han=$((SECONDS + 180))
    until docker_san_sang; do
        [ $SECONDS -ge $han ] && loi "Docker không phản hồi. Bấm biểu tượng Docker trên thanh menu, chọn Restart (hoặc Quit rồi mở lại), sau đó chạy lại file này."
        sleep 2
    done
fi

echo "[2/3] Chuẩn bị website và CSDL (lần đầu tải khoảng 1-2 GB, có thể mất 5-15 phút)..."
if ! dc build web; then
    # Không có mạng nhưng đã từng build thì dùng lại bản cũ
    docker image inspect webtrasua-web >/dev/null 2>&1 || loi "Không build được website. Hãy kiểm tra kết nối mạng và dung lượng trống."
    echo "      Không build lại được, dùng bản đã build lần trước."
fi
if ! dc up -d --no-build; then
    dc logs --tail 20
    loi "Không khởi động được. Xem thông báo ở trên (thường do cổng 64335 đang được dùng hoặc Docker thiếu bộ nhớ, cần ít nhất 4 GB)."
fi

echo "[3/3] Chờ website sẵn sàng..."
han=$((SECONDS + 180))
until curl -fs -m 60 -o /dev/null "$URL"; do
    if [ $SECONDS -ge $han ]; then
        dc logs --tail 30 web
        loi "Website không phản hồi."
    fi
    sleep 2
done
open "$URL"

echo
echo "====================================="
echo " Website:    $URL"
echo " Quản trị:   $URL/Admin/Login  (admin / admin123)"
echo " Khách hàng: khachhang / 123456"
echo "====================================="
echo
read -r -p "Nhấn Enter để TẮT website (dữ liệu được giữ lại)..." || exit 0
dc stop
echo "Đã tắt. Có thể đóng cửa sổ này."
