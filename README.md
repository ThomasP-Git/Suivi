# ✅ Suivi d'habitudes

Application mobile de **suivi d'habitudes** (sport, lecture, révisions…) développée en **C# avec .NET MAUI**.
L'objectif : cocher chaque jour ses habitudes et voir sa **série** de jours consécutifs.

> 🚧 **Projet en cours** — le modèle de données et le calcul des séries sont faits, l'interface est en construction.

## ✨ Fonctionnalités
- [x] Modèle `Habit` : nom + liste des jours où l'habitude a été faite
- [x] `IsDoneToday()` : savoir si l'habitude est cochée aujourd'hui (LINQ `Any`)
- [x] `CurrentStreak()` : calcul de la série de jours consécutifs
- [ ] Ajouter / supprimer une habitude depuis l'écran
- [ ] Cocher une habitude pour aujourd'hui
- [ ] Sauvegarde locale (SQLite)

## 🛠️ Technologies
- **C#**, **.NET 10 / .NET MAUI**
- Architecture **MVVM** (`ObservableCollection`, `INotifyPropertyChanged`)
- **LINQ**

## 📁 Structure
```
Suivi/
├── Models/Habit.cs               → une habitude + calcul de la série
├── ViewModels/MainViewModel.cs   → liste des habitudes, saisie d'une nouvelle habitude
└── MainPage.xaml                 → l'interface
```

## ▶️ Lancer le projet
1. Visual Studio 2026 avec la charge de travail *.NET Multi-platform App UI*
2. `git clone https://github.com/ThomasP-Git/Suivi.git`
3. Ouvrir `Suivi.slnx` → *Windows Machine* → ▶️

## 👤 Auteur
**Thomas Perez** — étudiant en Bachelor informatique à Genève · [GitHub](https://github.com/ThomasP-Git)
