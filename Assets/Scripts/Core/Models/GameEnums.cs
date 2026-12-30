namespace Outbreak.UI
{
    /// <summary>Daftar seluruh layar (screen) penuh yang ada di game OUTBREAK.</summary>
    public enum ScreenType
    {
        Splash,
        Loading,
        MainMenu,
        Heroes,
        Guns,
        HowToPlay,
        About,
        Settings,
        TopUp,
        Shop,
        DailyReward,
        GameplayHUD,
        MissionLoading
    }

    /// <summary>Profil awal sesi permainan (mulai dari nol atau demo semua terbuka).</summary>
    public enum StartProfile
    {
        FreshStart,
        AllUnlocked
    }

    /// <summary>Daftar jenis popup modal yang bisa muncul di atas layar aktif.</summary>
    public enum ModalType
    {
        None,
        Pause,
        Win,
        Lose,
        ConfirmBuy,
        NotEnoughCash,
        PurchaseSuccess,
        ConfirmQuit,
        UnlockSuccess,
        Revive,
        QuitGame,
        Tutorial
    }

    /// <summary>Kategori warna notifikasi singkat (toast) di layar.</summary>
    public enum ToastKind
    {
        Success,
        Warning,
        Info,
        Danger
    }

    /// <summary>Daftar 6 jenis musuh zombie yang muncul pada misi 1 sampai 5.</summary>
    public enum ZombieKind
    {
        Walker = 0,
        Runner = 1,
        Heavy = 2,
        Riot = 3,
        Toxic = 4,
        Boss = 5
    }
}
