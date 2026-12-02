set -e
TS=20261201
cp -n /boot/firmware/config.txt /boot/firmware/config.txt.bak-silite-$TS
cp -n /etc/default/pi-cam /etc/default/pi-cam.bak-silite-$TS
install -m 755 /tmp/pi-cam-led /usr/local/bin/pi-cam-led
if ! grep -q '^dtoverlay=ws2812-pio' /boot/firmware/config.txt; then
    printf '\n[all]\n# SiLite: LED halkasi icin Pi 5 PIO WS2812 surucusu (GPIO18 = pin 12, 16 LED)\ndtoverlay=ws2812-pio,gpio=18,num_leds=16\n' >> /boot/firmware/config.txt
fi
if ! grep -q '^NEOPIXEL_CMD=' /etc/default/pi-cam; then
    printf '\n# SiLite: ws281x_pwm surucusu yok; isik Pi 5 ws2812-pio (/dev/leds0) uzerinden\nNEOPIXEL_CMD="/usr/local/bin/pi-cam-led {r} {g} {b}"\n' >> /etc/default/pi-cam
fi
ls -la /boot/firmware/config.txt.bak-silite-$TS /etc/default/pi-cam.bak-silite-$TS /usr/local/bin/pi-cam-led
echo "--- config.txt (son)"; tail -4 /boot/firmware/config.txt
echo "--- /etc/default/pi-cam (son)"; tail -3 /etc/default/pi-cam
echo SETUP_DONE
