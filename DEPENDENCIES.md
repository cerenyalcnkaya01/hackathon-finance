# Proje Bağımlılıkları ve Kurulum Rehberi (DEPENDENCIES)

Bu belge, projenin farklı modülleri (Python, C++, C# ve yerel LLM) için gereken tüm kütüphaneleri ve araçları listeler.

## 1. Python (Core Service) Bağımlılıkları
```text
# Veri çekme ve analiz
yfinance>=0.2.0
pandas>=2.0.0
numpy>=1.24.0

# Grafik oluşturma
matplotlib>=3.7.0

# API sunucusu
fastapi>=0.100.0
uvicorn>=0.22.0

# Ollama ve HTTP istekleri
requests>=2.31.0

# C++ entegrasyonu (pybind11)
pybind11>=2.11.0
```

**Kurulum:** `pip install -r requirements.txt`

## 2. C++ (Optimization Worker) Bağımlılıkları
C++ katmanı yüksek performanslı indikatör hesaplamalarını gerçekleştirir.
- `CMake` (minimum v3.10)
- Modern bir C++ derleyicisi (GCC, Clang veya MSVC — C++17 veya üzeri)
- `pybind11`

## 3. C# (Kullanıcı Arayüzü - UI) Bağımlılıkları
Masaüstü arayüzü (.NET) için gerekenler:
- `.NET 9.0 SDK`
- **NuGet Paketleri:**
  - `LiveChartsCore.SkiaSharpView.WPF`
  - `Microsoft.Extensions.Http`
  - `Newtonsoft.Json`

## 4. Yerel Dil Modeli (Ollama & LLM)
Sistem yerel ortamda çalışacak şekilde tasarlanmıştır:

### A. Ollama Kurulumu
1. [ollama.com](https://ollama.com/) adresinden Ollama yüklenebilir veya Docker (`ollama/ollama`) üzerinden çalıştırılabilir.
2. Ollama servisi varsayılan olarak `http://localhost:11434` portundan hizmet verir.

### B. Dil Modeli İndirme
Terminal üzerinden model indirilebilir:
- `ollama pull llama3.1` (8B model)
- veya `ollama pull mistral`

### C. GGUF Modelleri (Manuel Yükleme)
Özel bir `.gguf` modeli kullanılacaksa:
1. Dosya `models/` klasörüne yerleştirilir (git tarafından yoksayılır).
2. `Modelfile` içerisinde `FROM ./models/<model_adi>.gguf` satırı güncellenerek Ollama'ya aktarılır.
