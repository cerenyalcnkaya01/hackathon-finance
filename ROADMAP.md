# Geliştirme Yol Haritası (ROADMAP)

> **Tarih:** 2026-05-06

Aşağıdaki yol haritası, geliştirme ekibi tarafından aşamalı olarak planlanmış ve yürütülmüştür.

## Aşama 1: Temel Kurulum (Setup) - [Tamamlandı]
- [x] GitHub Repository oluşturulması.
- [x] `.gitignore` ve mimari dokümanların (`ARCHITECTURE.md`, `ROADMAP.md`) oluşturulması.
- [x] Geliştirme ortamı ve klasör yapısının kurulması.

## Aşama 2: Veri Çekme ve Analiz Modülü (Python) - [Tamamlandı]
- [x] Borsa verilerini çekmek için Python scriptlerinin (`yfinance` ile) hazırlanması.
- [x] Temel teknik analiz indikatörlerinin (RSI, MACD, MA) hesaplanması.

## Aşama 3: Yerel Dil Modeli Entegrasyonu (Ollama) - [Tamamlandı]
- [x] Local Ollama kurulumu (Llama 3.1).
- [x] Python üzerinden Ollama API'sine bağlanılması.
- [x] Hisse verilerini analiz etmek üzere prompt şablonlarının tasarlanması.

## Aşama 4: Performans Optimizasyonu (C++) - [Tamamlandı]
- [x] Yoğun hesaplama içeren indikatör döngülerinin C++'a taşınması (`pybind11`).
- [x] C++ kodunun derlenip Python içerisinden çağrılması.

## Aşama 5: Kullanıcı Arayüzü (C#) - [Tamamlandı]
- [x] C# (.NET 9 WPF) ile masaüstü arayüzü oluşturulması.
- [x] Python FastAPI servisi ile C# arayüzü arasında HTTP bağlantısı kurulması.
- [x] Hisse tarama kriterlerinin, grafiklerin ve analiz yorumlarının ekranda gösterilmesi.

## Aşama 6: Docker ve Dağıtım (Deployment) - [Tamamlandı / Geliştirme]
- [x] `Dockerfile` ve `docker-compose.yml` yapılandırmalarının hazırlanması.
- [x] GitHub Actions CI hattının (Python sözdizimi ve .NET Release derleme) eklenmesi.
- [ ] Birim ve entegrasyon testlerinin genişletilmesi.
