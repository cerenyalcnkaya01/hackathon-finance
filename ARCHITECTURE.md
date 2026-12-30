# Proje Mimarisi (ARCHITECTURE)

> **Tarih:** 2026-05-06

## 1. Genel Bakış
Bu proje, borsa hisselerini belirli kriterlere göre tarayan, analiz eden ve yerel bir LLM (Ollama) ile karar desteği sağlayan bir borsa analiz uygulamasıdır.
Uygulama mikroservis/modüler bir mimari benimsenerek tasarlanmıştır.

## 2. Sistem Bileşenleri

### 2.1. Python Core Service (Veri ve LLM Katmanı)
- **Görev:** Piyasa verilerini çekmek, indikatör hesaplamalarını yapmak ve Ollama modeline istek göndererek analiz sonuçlarını üretmek.
- **Teknoloji:** Python 3.10+, FastAPI, Pandas, NumPy, yfinance.

### 2.2. C++ Optimization Worker (Performans Katmanı)
- **Görev:** Yüksek miktarda fiyat verisini taramak ve teknik indikatör hesaplamalarını düşük gecikmeyle çalıştırmak.
- **Teknoloji:** Modern C++17, `pybind11`, CMake.

### 2.3. C# UI Client (Kullanıcı Arayüzü)
- **Görev:** Son kullanıcıya analiz sonuçlarını, grafikleri ve hisse tarama ekranlarını sunmak.
- **Teknoloji:** C# (.NET 9), WPF, LiveChartsCore (SkiaSharp).

### 2.4. Yerel Dil Modeli Entegrasyonu (Ollama)
- **Görev:** Taranan verilerin ve teknik sinyallerin finansal yorumunu üretmek ve kullanıcıya doğal dilde içgörüler sunmak.
- **Teknoloji:** Ollama (Llama 3.1 8B), yerel HTTP API (`localhost:11434`).

## 3. GitHub Flow ve Branch Stratejisi
- `main`: Sadece kararlı sürümlerin bulunduğu, PR ile kod kabul eden ana branch.
- `feature/*`: Yeni bileşenler geliştirilirken (Örn: `feature/python-fastapi-setup`).
- `fix/*`: Hata düzeltmeleri.

## 4. Docker Mimarisi
Sistem `docker-compose.yml` kullanılarak konteyner ortamında ayağa kaldırılır:
- `bot-api`: Python FastAPI backend konteyneri
- `ollama-service`: Ollama LLM servis konteyneri
- Masaüstü istemcisi (`csharp_ui`): Windows ortamında yerel olarak çalışır ve API servisine bağlanır.
