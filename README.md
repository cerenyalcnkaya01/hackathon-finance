# Borsa AI Bot — SolveX Hackathon 2026

![CI](https://github.com/cerenyalcnkaya01/hackathon-finance/actions/workflows/ci.yml/badge.svg)
![Version](https://img.shields.io/badge/version-v1.2-blue.svg)
![.NET](https://img.shields.io/badge/.NET-9.0-512BD4.svg)
![Python](https://img.shields.io/badge/Python-3.10+-3776AB.svg)
![C++](https://img.shields.io/badge/C++-17-00599C.svg)
![Docker](https://img.shields.io/badge/Docker-ready-2496ED.svg)
![License](https://img.shields.io/badge/license-All%20Rights%20Reserved-red.svg)

**🇹🇷 Türkçe** · **🇬🇧 English**

---

## 🇹🇷 Türkçe

### Proje Özeti
**Borsa AI Bot**, **SolveX Hackathon 2026 / ISUBÜ Hackathon** kapsamında geliştirilmiş, üç katmanlı bir finansal analiz ve hisse tarama platformudur. Gerçek zamanlı piyasa verilerini işler, teknik indikatörleri yüksek performanslı bir C++ motoruyla hesaplar, yerel **Ollama (Llama 3.1)** dil modeliyle yorumlar ve sonuçları modern bir **C# (.NET 9 WPF)** masaüstü arayüzü (ve isteğe bağlı Web Dashboard) üzerinden sunar.

### 3 Katmanlı Mimari
| Katman | Teknoloji | Görev |
| :--- | :--- | :--- |
| **Masaüstü Arayüzü (UI)** | C# `.NET 9` WPF, `LiveChartsCore` (SkiaSharp) | Profil yönetimi, hisse tarama ekranları, etkileşimli grafikler ve LLM yorum paneli (`csharp_ui/`). |
| **Backend & Analiz Çekirdeği** | Python `3.10+`, FastAPI, Pandas, NumPy, yfinance | REST API servisi (`api_server.py`), veri çekme, haber duygu analizi (`ekleme/news_scraper.py`) ve pipeline yönetimi (`python_core/`). |
| **Performans Motoru** | C++17, `pybind11`, CMake | Yoğun teknik indikatör hesaplamalarının (RSI, MACD, MA vb.) Python'dan çağrılarak düşük gecikmeyle çalıştırılması (`cpp_core/`). |
| **Yerel LLM Çıkarımı** | Ollama (`llama3.1`) | Teknik sinyalleri doğal dilde analiz edip özetleyen yerel servis (`localhost:11434`). |
| **Konteynerizasyon** | Docker & Docker Compose | Backend ve Ollama servislerinin izole ve tekrarlanabilir şekilde çalıştırılması. |

### Kurulum ve Çalıştırma

#### 1. Docker ile (Önerilen)
```bash
docker-compose up -d
```
API ve Web Dashboard varsayılan olarak `http://localhost:8000` adresinde erişilebilir olur.

#### 2. Python Backend (Yerel)
```bash
pip install -r requirements.txt
python api_server.py
```

#### 3. C++ İndikatör Modülü (İsteğe Bağlı Derleme)
```bash
cd cpp_core
cmake -B build
cmake --build build --config Release
```

#### 4. C# WPF Masaüstü İstemcisi
```bash
dotnet build csharp_ui/csharp_ui.csproj -c Release
dotnet run --project csharp_ui/csharp_ui.csproj -c Release
```

### Lisans
**All Rights Reserved** — Bu depo yalnızca portföy incelemesi amacıyla paylaşılmaktadır. Ayrıntılar için [LICENSE](LICENSE) dosyasına bakın.

---

## 🇬🇧 English

### Overview
**Borsa AI Bot** is a three-tier financial analysis and stock screening platform developed for **SolveX Hackathon 2026 / ISUBÜ Hackathon**. It fetches market data, accelerates technical indicator calculations with a native C++ engine, generates insights via a local **Ollama (Llama 3.1)** LLM, and visualizes results in a **C# (.NET 9 WPF)** desktop client (alongside a web dashboard).

### 3-Tier Architecture
| Layer | Stack | Responsibility |
| :--- | :--- | :--- |
| **Desktop UI** | C# `.NET 9` WPF, `LiveChartsCore` (SkiaSharp) | Profile management, stock screener views, interactive charts, and LLM insight panel (`csharp_ui/`). |
| **Backend & Analysis Core** | Python `3.10+`, FastAPI, Pandas, NumPy, yfinance | REST API server (`api_server.py`), market data ingestion, news sentiment analysis (`ekleme/news_scraper.py`), and analysis pipelines (`python_core/`). |
| **Indicator Engine** | C++17, `pybind11`, CMake | High-throughput native technical indicator computations exposed to Python (`cpp_core/`). |
| **Local LLM Inference** | Ollama (`llama3.1`) | Local natural-language interpretation of technical signals (`localhost:11434`). |
| **Deployment** | Docker & Docker Compose | Containerized orchestration for the API and Ollama services. |

### Build & Run

#### 1. Docker Compose (Recommended)
```bash
docker-compose up -d
```
The API and web dashboard will be available at `http://localhost:8000`.

#### 2. Python Backend (Local)
```bash
pip install -r requirements.txt
python api_server.py
```

#### 3. C++ Indicator Extension (Optional)
```bash
cd cpp_core
cmake -B build
cmake --build build --config Release
```

#### 4. C# WPF Desktop Client
```bash
dotnet build csharp_ui/csharp_ui.csproj -c Release
dotnet run --project csharp_ui/csharp_ui.csproj -c Release
```

### Repository Layout
```text
├── api_server.py          # FastAPI backend entry point
├── main.py                # CLI pipeline runner
├── download_model.py      # Local LLM helper
├── python_core/           # Data fetching, charting, indicators, screening, Ollama client
├── cpp_core/              # C++17 + pybind11 indicator engine
├── csharp_ui/             # .NET 9 WPF desktop client
├── BorsaAI_Setup/         # Windows setup helper project
├── web_ui/                # Static web dashboard
├── ekleme/                # News scraper utility
├── Dockerfile
├── docker-compose.yml
└── Modelfile
```

### License
**All Rights Reserved** — Published solely for portfolio review. See [LICENSE](LICENSE) for details.
