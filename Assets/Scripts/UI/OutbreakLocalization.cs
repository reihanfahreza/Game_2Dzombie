using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Outbreak.UI
{
    public enum GameLanguage
    {
        English = 0,
        Indonesian = 1
    }

    /// <summary>
    /// English / Indonesian UI text. English is the authoring language, so every English string in the
    /// scene and in code is its own lookup key; anything without an entry (names, numbers, prices) stays as is.
    /// Format strings use {0}, {1} placeholders, which every translation must keep.
    /// </summary>
    public static class OutbreakLocalization
    {
        public static GameLanguage Current { get; private set; } = GameLanguage.English;

        private static readonly Dictionary<string, string> EnToId = new Dictionary<string, string>
        {
            // --- General / navigation ---
            { "PLAY", "MAIN" },
            { "BACK", "KEMBALI" },
            { "HOME", "MENU" },
            { "SHOP", "TOKO" },
            { "HEROES", "HERO" },
            { "GUNS", "SENJATA" },
            { "ABOUT", "TENTANG" },
            { "SETTINGS", "PENGATURAN" },
            { "OPTIONS", "OPSI" },
            { "HOW TO PLAY", "CARA BERMAIN" },
            { "DAILY", "HARIAN" },
            { "DAILY REWARD", "HADIAH HARIAN" },
            { "CASH", "UANG" },
            { "LOADING", "MEMUAT" },
            { "TIP", "TIPS" },
            { "CLAIM", "KLAIM" },
            { "BUY", "BELI" },
            { "CANCEL", "BATAL" },
            { "NEXT", "LANJUT" },
            { "RETRY", "ULANGI" },
            { "RESUME", "LANJUTKAN" },
            { "RESTART", "MULAI ULANG" },
            { "STAY", "BERTAHAN" },
            { "LEAVE", "KELUAR" },
            { "LOCKED", "TERKUNCI" },
            { "SELECT", "PILIH" },
            { "SELECTED", "DIPILIH" },
            { "EQUIP", "PAKAI" },
            { "EQUIPPED", "DIPAKAI" },
            { "TODAY", "HARI INI" },
            { "COMING SOON", "SEGERA HADIR" },
            { "UNLOCKED!", "TERBUKA!" },
            { "UNLOCK", "BUKA" },
            { "Version 0.1", "Versi 0.1" },

            // --- Loading screen ---
            { "Buy medkits in the SHOP and press E during a mission", "Beli medkit di TOKO dan tekan E saat misi" },
            { "to restore your health.", "untuk memulihkan darahmu." },

            // --- Mission loading screen ---
            { "TARGET LOCKED  •  ZONE {0:00}", "TARGET TERKUNCI  •  ZONA {0:00}" },
            { "MISSION", "MISI" },
            { "GET READY, SURVIVOR", "BERSIAP, SURVIVOR" },
            { "DEPLOYING", "BERANGKAT" },
            { "{0} SEC", "{0} DTK" },
            { "Out of ammo? Press Q to open an AMMO BOX.", "Peluru habis? Tekan Q untuk buka KOTAK AMMO." },
            { "Low on HP? Press E to use a MEDKIT.", "HP tipis? Tekan E untuk pakai MEDKIT." },

            // --- Main menu / missions ---
            { "SELECT MISSION", "PILIH MISI" },
            { "ALL CLEAR", "SEMUA SELESAI" },
            { "{0} OF 5 CLEARED", "{0} DARI 5 SELESAI" },
            { "MAP", "PETA" },
            { "MISSION MAP", "PETA MISI" },
            { "Tap a mission pin to see its details", "Ketuk pin misi untuk melihat detailnya" },
            { "ALL MISSIONS", "SEMUA MISI" },
            { "CLEARED!", "SELESAI!" },
            { "REPLAY FOR 3 STARS", "ULANGI UNTUK 3 BINTANG" },
            { "REPLAY", "ULANG" },
            { "CLEAR MISSION {0} FIRST", "SELESAIKAN MISI {0} DULU" },
            { "TIME LIMIT  {0} SEC", "BATAS WAKTU  {0} DTK" },
            { "HIGHWAY", "JALAN RAYA" },
            { "BRIDGE", "JEMBATAN" },
            { "WATER TOWER", "MENARA AIR" },
            { "DOWNTOWN", "PUSAT KOTA" },
            { "THE NEST", "SARANG" },
            { "NORMAL", "NORMAL" },
            { "MISSION 1", "MISI 1" },
            { "MISSION 2", "MISI 2" },
            { "MISSION 3", "MISI 3" },
            { "MISSION 4", "MISI 4" },
            { "MISSION 5", "MISI 5" },
            { "MISSION {0}", "MISI {0}" },
            { "OBJECTIVE", "TUJUAN" },
            { "TIME", "WAKTU" },
            { "REWARD", "HADIAH" },
            { "+{0} (REPLAY)", "+{0} (ULANG)" },
            { "CLEAR MISSION {0}", "TAMATKAN MISI {0}" },
            { "DAILY REWARD READY", "HADIAH HARIAN SIAP" },
            { "Claim it from the main menu.", "Klaim dari menu utama." },
            { "EASY", "MUDAH" },
            { "HARD", "SULIT" },
            { "EXPERT", "AHLI" },
            { "NIGHTMARE", "MIMPI BURUK" },
            { "KILL 20 ZOMBIE", "BUNUH 20 ZOMBIE" },
            { "SURVIVE 150 SEC", "BERTAHAN 150 DTK" },
            { "DEFEND BARRICADE", "JAGA BARIKADE" },
            { "SURVIVE TOXIC FOG", "LEWATI KABUT RACUN" },
            { "SLAY MUTANT BOSS", "BUNUH BOS MUTAN" },
            { "90 SEC • BRIDGE ZONE", "90 DTK • ZONA JEMBATAN" },
            { "4 WAVES • RUNNERS", "4 WAVE • PELARI" },
            { "KILL 65 • HP > 50%", "BUNUH 65 • HP > 50%" },
            { "240 SEC • NO MEDKIT", "240 DTK • TANPA MEDKIT" },
            { "100 ZOMBIE + TYRANT", "100 ZOMBIE + TIRAN" },
            { "4/4 WAVES", "4/4 WAVE" },
            { "6/6 WAVES", "6/6 WAVE" },
            { "1/4 WAVES", "1/4 WAVE" },
            { "1/6 WAVES", "1/6 WAVE" },
            { "BOSS 0/1", "BOS 0/1" },
            { "BOSS SLAIN", "BOS TUMBANG" },
            { "BOSS ALIVE", "BOS HIDUP" },

            // --- Gameplay HUD ---
            { "MOVE", "GERAK" },
            { "SHOOT", "TEMBAK" },
            { "CLICK", "KLIK" },
            { "RELOADING", "ISI ULANG" },
            { "NO AMMO!", "AMMO HABIS!" },
            { "REVIVED!", "BANGKIT!" },
            { "BOSS!", "BOS!" },
            { "BOSS", "BOS" },
            { "SLAIN", "TUMBANG" },
            { "OUT OF AMMO!", "PELURU HABIS!" },
            { "LOW HP!", "HP RENDAH!" },
            { "Press E to use a medkit.", "Tekan E untuk pakai medkit." },
            { "No medkits left!", "Medkit habis!" },
            { "HEALED!", "PULIH!" },
            { "+{0} HP restored.", "+{0} HP dipulihkan." },
            { "AMMO BOX OPENED!", "KOTAK AMMO DIBUKA!" },
            { "+{0} ammo added.", "+{0} peluru ditambah." },
            { "Back in the fight with full HP.", "Kembali bertarung dengan HP penuh." },
            { "Press Q to open an AMMO BOX.", "Tekan Q untuk buka KOTAK AMMO." },
            { "Buy an AMMO BOX in the SHOP.", "Beli KOTAK AMMO di TOKO." },

            // --- Tutorial ---
            { "TUTORIAL", "PANDUAN" },
            { "SKIP", "LEWATI" },
            { "START", "MULAI" },
            { "Use W A S D to move around.", "Pakai W A S D untuk bergerak." },
            { "Click the left mouse button to shoot.", "Klik kiri mouse untuk menembak." },
            { "Press E to use a MEDKIT when you're hurt.", "Tekan E untuk pakai MEDKIT saat terluka." },
            { "Press Q to open an AMMO BOX when you run out.", "Tekan Q untuk buka KOTAK AMMO saat peluru habis." },
            { "Finish the objective before the timer hits 0.", "Selesaikan target sebelum waktu habis." },
            { "Your HP and ammo are in the top-left panel.", "HP dan peluru ada di panel kiri atas." },

            // --- Pause / win / lose / popups ---
            { "GAME PAUSED", "GAME DIJEDA" },
            { "Take a breather, survivor.", "Tarik napas dulu, survivor." },
            { "VICTORY", "MENANG" },
            { "DEFEAT", "KALAH" },
            { "MISSION {0} UNLOCKED!", "MISI {0} TERBUKA!" },
            { "HP LEFT", "SISA HP" },
            { "KILLS", "KILL" },
            { "TIME'S UP!", "WAKTU HABIS!" },
            { "YOU DIED!", "KAMU GUGUR!" },
            { "Buy a REVIVE to get a second chance.", "Beli REVIVE untuk kesempatan kedua." },
            { "Keep moving and focus on the objective.", "Terus bergerak dan fokus ke target." },
            { "LATER", "NANTI" },
            { "New gun added to your arsenal.", "Senjata baru masuk ke persenjataanmu." },
            { "YOU'RE DOWN!", "KAMU TUMBANG!" },
            { "Use 1 REVIVE and keep", "Pakai 1 REVIVE dan" },
            { "fighting with 100% HP?", "lanjut dengan HP 100%?" },
            { "YOU HAVE  x{0}", "PUNYA  x{0}" },
            { "GIVE UP", "MENYERAH" },
            { "QUIT GAME?", "KELUAR GAME?" },
            { "Close OUTBREAK and go to desktop?", "Tutup OUTBREAK dan kembali ke desktop?" },
            { "Progress isn't saved in this version.", "Progres tidak tersimpan di versi ini." },
            { "QUIT", "TUTUP" },
            { "QUIT GAME", "KELUAR GAME" },
            { "BACK TO MENU?", "KEMBALI KE MENU?" },
            { "Leave the mission?", "Keluar dari misi?" },
            { "Your progress in this mission will be lost.", "Progres di misi ini akan hilang." },
            { "BUY ITEM?", "BELI ITEM?" },
            { "NOT ENOUGH CASH", "UANG TIDAK CUKUP" },
            { "You need {0} more cash for this item.", "Kamu butuh {0} uang lagi untuk item ini." },
            { "YOUR CASH  {0}", "UANG KAMU  {0}" },
            { "PRICE  {0}", "HARGA  {0}" },
            { "PURCHASED!", "BERHASIL DIBELI!" },
            { "was added to your items.", "sudah masuk ke item kamu." },
            { "Payments aren't available in this test version.", "Pembayaran belum tersedia di versi tes ini." },

            // --- Heroes & guns ---
            { "STATS", "STATISTIK" },
            { "GUN 1 / 3", "SENJATA 1 / 3" },
            { "GUN {0} / 3", "SENJATA {0} / 3" },
            { "Pick another hero from the list.", "Pilih hero lain dari daftar." },
            { "This hero isn't available yet.", "Hero ini belum tersedia." },
            { "Tap SELECT to play as this hero.", "Tekan PILIH untuk main pakai hero ini." },
            { "Pick another gun from the list.", "Pilih senjata lain dari daftar." },
            { "You own this gun.", "Kamu punya senjata ini." },
            { "DAY 7 DAILY CHEST", "PETI HARIAN HARI 7" },
            { "DAY 7 CHEST", "PETI HARI 7" },
            { "BUY {0}", "BELI {0}" },
            { "Unlock: Day 7 Daily Chest", "Buka: Peti Harian Hari 7" },
            { "Unlock this gun with cash\nearned from missions.", "Buka senjata ini pakai uang\nhasil dari misi." },
            { "SHOTGUN  •  7 PELLETS  •  PERMANENT", "SHOTGUN  •  7 PELET  •  PERMANEN" },

            // --- Shop ---
            { "Buy supplies for your missions", "Beli perlengkapan untuk misimu" },
            { "MEDKIT PACK", "PAKET MEDKIT" },
            { "AMMO BOX", "KOTAK AMMO" },
            { "AMMO PACK", "PAKET AMMO" },
            { "x3  •  +25 HP each", "x3  •  +25 HP/item" },
            { "x5  •  +25 HP each", "x5  •  +25 HP/item" },
            { "1 EXTRA LIFE • MAX 1/GAME", "1 NYAWA EKSTRA • MAKS 1/GAME" },
            { "1 EXTRA LIFE", "1 NYAWA EKSTRA" },
            { "SAVE 20%", "HEMAT 20%" },
            { "SAVE 25%", "HEMAT 25%" },
            { "BEST VALUE", "PALING HEMAT" },
            { "MAX 1/GAME", "MAKS 1/GAME" },
            { "POPULAR", "POPULER" },
            { "EFFECT", "EFEK" },
            { "OWNED", "DIMILIKI" },
            { "QUANTITY", "JUMLAH" },
            { "Restores 25 HP instantly.", "Memulihkan 25 HP seketika." },
            { "Press E during a mission to use it.", "Tekan E saat misi untuk memakainya." },
            { "Three medkits, +25 HP each.", "Tiga medkit, +25 HP per item." },
            { "Press E during a mission to use one.", "Tekan E saat misi untuk memakai satu." },
            { "Five medkits, +25 HP each.", "Lima medkit, +25 HP per item." },
            { "Refills 30 ammo instantly.", "Menambah 30 peluru seketika." },
            { "Press Q during a mission to use it.", "Tekan Q saat misi untuk memakainya." },
            { "Four ammo boxes, 30 ammo each.", "Empat kotak ammo, 30 peluru per kotak." },
            { "Press Q during a mission to use one.", "Tekan Q saat misi untuk memakai satu." },
            { "Get back up once per game.", "Bangkit sekali per game." },
            { "Restores 100% HP + shockwave.", "Pulih 100% HP + gelombang kejut." },

            // --- Daily reward ---
            { "Log in every day for bigger rewards", "Masuk tiap hari untuk hadiah lebih besar" },
            { "LOGIN STREAK", "LOGIN BERUNTUN" },
            { "NEXT REWARD IN", "HADIAH BERIKUTNYA" },
            { "READY!", "SIAP!" },
            { "MYSTERY CHEST", "PETI MISTERI" },
            { "DAY 1", "HARI 1" },
            { "DAY 2", "HARI 2" },
            { "DAY 3", "HARI 3" },
            { "DAY 4", "HARI 4" },
            { "DAY 5", "HARI 5" },
            { "DAY 6", "HARI 6" },
            { "DAY 7", "HARI 7" },
            { "DAY {0}", "HARI {0}" },
            { "STREAK  {0} / 7", "BERUNTUN  {0} / 7" },
            { "CLAIM DAY {0}", "KLAIM HARI {0}" },
            { "OPEN MYSTERY CHEST", "BUKA PETI MISTERI" },
            { "COME BACK TOMORROW", "KEMBALI BESOK" },
            { "ALL 7 DAYS CLAIMED!", "7 HARI SUDAH DIKLAIM!" },
            { "Day {0} reward is ready to claim!", "Hadiah Hari {0} siap diklaim!" },
            { "Come back tomorrow for Day {0}", "Kembali besok untuk Hari {0}" },
            { "Day 7 Bonus Chest unlocks the exclusive HAZMAT Rifle!", "Peti Bonus Hari 7 membuka senapan HAZMAT!" },
            { "All 7 days claimed! A new cycle starts tomorrow.", "Semua 7 hari diklaim! Siklus baru mulai besok." },
            { "Test mode: click to restart the 7-day cycle.", "Mode tes: klik untuk ulang siklus 7 hari." },
            { "REWARD CLAIMED!", "HADIAH DIKLAIM!" },
            { "HAZMAT + 300 CASH + 1 REVIVE", "HAZMAT + 300 UANG + 1 REVIVE" },
            { "Equip it in GUNS. Cash & revive added.", "Pakai di SENJATA. Uang & revive ditambah." },
            { "Day {0} reward added to your account.", "Hadiah Hari {0} masuk ke akunmu." },

            // --- Top up ---
            { "Choose a cash pack", "Pilih paket uang" },
            { "PAY WITH", "BAYAR DENGAN" },
            { "BANK TRANSFER", "TRANSFER BANK" },

            // --- How to play ---
            { "GOAL", "SASARAN" },
            { "TIME LIMIT", "BATAS WAKTU" },
            { "90 SEC", "90 DTK" },
            { "Survive the horde and", "Bertahan dari gerombolan" },
            { "clear all missions.", "dan tamatkan semua misi." },
            { "Press W, A, S, D", "Tekan W, A, S, D" },
            { "to move up, down,", "untuk gerak ke atas," },
            { "left, and right.", "bawah, kiri, kanan." },
            { "LEFT", "KIRI" },
            { "RIGHT", "KANAN" },
            { "UP", "ATAS" },
            { "DOWN", "BAWAH" },
            { "Click the left mouse", "Klik tombol kiri" },
            { "button to shoot", "mouse untuk menembak" },
            { "the zombies ahead.", "zombie di depan." },
            { "LEFT CLICK", "KLIK KIRI" },
            { "HEAL", "PULIHKAN" },
            { "Buy medkits in the", "Beli medkit di" },
            { "SHOP, then press E", "TOKO, lalu tekan E" },
            { "during a mission to", "saat misi untuk" },
            { "restore your health.", "memulihkan darahmu." },
            { "GET PAID", "DAPAT UANG" },
            { "Complete missions to", "Selesaikan misi untuk" },
            { "earn money, or top it", "dapat uang, atau top up" },
            { "up with the + button.", "lewat tombol +." },

            // --- About ---
            { "CREDITS", "KREDIT" },
            { "Survive in a city that fell apart.", "Bertahan di kota yang hancur." },
            { "Complete 5 missions, earn money,", "Selesaikan 5 misi, kumpulkan uang," },
            { "and unlock new weapons.", "dan buka senjata baru." },
            { "GAME DESIGN & PROGRAMMING", "DESAIN GAME & PEMROGRAMAN" },
            { "ART, UI & SOUND", "SENI, UI & SUARA" },
            { "UI & LAYERS", "UI & LAYER" },
            { "CHARACTERS & SFX", "KARAKTER & SFX" },
            { "ZOMBIES", "ZOMBIE" },
            { "SOUND EFFECTS", "EFEK SUARA" },

            // --- Settings ---
            { "SOUND", "SUARA" },
            { "MUSIC", "MUSIK" },
            { "SFX VOLUME", "VOLUME SFX" },
            { "MUSIC VOLUME", "VOLUME MUSIK" },
            { "FULLSCREEN", "LAYAR PENUH" },
            { "HD GRAPHIC", "GRAFIK HD" },
            { "LANGUAGE", "BAHASA" },

            // --- UI Kit v13 (Lobby, Select Mission, Daily Popup, Profile, Survival Guide, Battlepass) ---
            { "PROFILE", "PROFIL" },
            { "GUIDE", "PETUNJUK" },
            { "SOON", "SEGERA" },
            { "GUN", "SENPI" },
            { "DEPLOY", "MULAI MISI" },
            { "OPEN", "TERBUKA" },
            { "CLEARED", "SELESAI" },
            { "STARS", "BINTANG" },
            { "BEST TIME", "WAKTU TERBAIK" },
            { "CLEARS", "TUNTAS" },
            { "Pick a mission, then deploy.", "Pilih misi, lalu mulai." },
            { "CLEAR MISSION {0} TO UNLOCK", "SELESAIKAN MISI {0} UNTUK BUKA" },
            { "Clear the mission", "Selesaikan misi" },
            { "Clear with HP above 50%", "Menang dengan HP di atas 50%" },
            { "Clear with 30+ sec left", "Menang dengan sisa waktu 30+ dtk" },
            { "Survive until timer ends", "Bertahan sampai waktu habis" },
            { "MAP 1 • CITY", "MAP 1 • KOTA" },
            { "MAP 2 • DUSK", "MAP 2 • SENJA" },
            { "DAILY REWARDS", "BONUS HARIAN" },
            { "CLAIMED", "DIKLAIM" },
            { "TOMORROW", "BESOK" },
            { "{0} / 7 claimed", "{0} / 7 diklaim" },
            { "Log in every day to claim free supplies.\nDay 7 unlocks the HAZMAT Rifle + bonus!", "Masuk tiap hari untuk suplai gratis.\nHari 7 membuka Senapan HAZMAT + bonus!" },
            { "Unlocks HAZMAT Rifle\n+ 300 Cash + 1 Revive", "Membuka Senapan HAZMAT\n+ 300 Uang + 1 Revive" },
            { "Next reward in {0}", "Hadiah berikut dalam {0}" },
            { "Day {0} ready to claim!", "Hari {0} siap diklaim!" },
            { "OVERVIEW", "RINGKASAN" },
            { "CHANGE BACKGROUND", "GANTI LATAR" },
            { "PROFILE BACKGROUND", "LATAR PROFIL" },
            { "COLLECTION", "KOLEKSI" },
            { "Click an item you own to equip it", "Klik item yang dimiliki untuk dipakai" },
            { "MISSIONS CLEARED", "MISI SELESAI" },
            { "ZOMBIES KILLED", "ZOMBIE DIBUNUH" },
            { "CASH EARNED", "UANG DIDAPAT" },
            { "TIME PLAYED", "WAKTU MAIN" },
            { "{0} / 15 STARS", "{0} / 15 BINTANG" },
            { "{0} / 5 MISSIONS", "{0} / 5 MISI" },
            { "Survivor since v0.1", "Penyintas sejak v0.1" },
            { "FREE", "GRATIS" },
            { "APPLY", "TERAPKAN" },
            { "Earn stars in missions to unlock more backgrounds.", "Kumpulkan bintang dari misi untuk buka latar baru." },
            { "CITY STREETS", "JALAN KOTA" },
            { "DUSK DISTRICT", "DISTRIK SENJA" },
            { "CITY MAP", "PETA KOTA" },
            { "SAFEHOUSE", "MARKAS AMAN" },
            { "RED ZONE", "ZONA MERAH" },
            { "GOLDEN HOUR", "SENJA EMAS" },
            { "MADE BY", "DIBUAT OLEH" },
            { "Made with Unity 6", "Dibuat dengan Unity 6" },
            { "Click a member to see their job", "Klik anggota untuk lihat tugasnya" },
            { "MEMBER INFO", "INFO ANGGOTA" },
            { "JOBDESK", "TUGAS" },
            { "SURVIVAL GUIDE", "PANDUAN BERTAHAN" },
            { "Everything you need to stay alive", "Semua yang perlu kamu tahu untuk bertahan" },
            { "BASICS", "DASAR" },
            { "GEAR", "PERLENGKAPAN" },
            { "ITEMS", "PERBEKALAN" },
            { "MISSIONS", "DAFTAR MISI" },
            { "MISSIONS & STARS", "MISI & BINTANG" },
            { "4 CONTROLS", "4 KONTROL" },
            { "5 MISSIONS", "5 MISI" },
            { "3 HEROES", "3 HERO" },
            { "3 GUNS", "3 SENJATA" },
            { "RELOAD & AMMO", "ISI ULANG & AMMO" },
            { "Complete the mission objective before time runs out. Keep HP above 0 (and above 50% in Mission 3).", "Selesaikan tujuan misi sebelum waktu habis. Jaga HP di atas 0 (dan di atas 50% di Misi 3)." },
            { "Press W, A, S, D (or Arrows)\nto move up, down, left,\nand right across the road.", "Tekan W, A, S, D (atau Panah)\nuntuk bergerak ke atas, bawah,\nkiri, dan kanan di jalan." },
            { "Hold Left Click or Spacebar\nto shoot zombies ahead.\nAim left/right with cursor.", "Tahan Klik Kiri atau Spasi\nuntuk menembak zombie.\nArahkan kiri/kanan dengan kursor." },
            { "Press E (or H) to use a\nMedkit and restore +25 HP\n(1.5s cooldown; off in M4).", "Tekan E (atau H) untuk pakai\nMedkit dan pulihkan +25 HP\n(jeda 1,5 dtk; nonaktif di M4)." },
            { "Press R to reload magazine.\nPress Q to open an Ammo Box\nfor +30 reserve bullets.", "Tekan R untuk isi ulang mag.\nTekan Q untuk buka Kotak Ammo\n(+30 peluru cadangan)." },
            { "max 3 per mission", "maks 3 per misi" },
            { "GOOD TO KNOW", "PERLU DIKETAHUI" },
            { "Clear a mission to unlock the next one.", "Selesaikan misi untuk membuka misi berikutnya." },
            { "Replay cleared missions for more stars (30% cash).", "Ulangi misi selesai untuk bintang lebih (30% uang)." },
            { "Stars unlock new profile backgrounds.", "Bintang membuka latar profil baru." },
            { "ALL", "SEMUA" },
            { "ALL ROLES", "SEMUA PERAN" },
            { "BALANCED", "SEIMBANG" },
            { "FAST", "CEPAT" },
            { "ALL TYPES", "SEMUA JENIS" },
            { "RIFLE", "SENAPAN" },
            { "3 heroes  •  click a card for details", "3 hero  •  klik kartu untuk detail" },
            { "3 guns  •  click a card for details", "3 senjata  •  klik kartu untuk detail" },
            { "STATS EXPLAINED", "PENJELASAN STAT" },
            { "ALL HEROES", "SEMUA HERO" },
            { "ALL GUNS", "SEMUA SENJATA" },
            { "STARTER", "AWAL" },
            { "HOW TO USE", "CARA PAKAI" },
            { "WHERE TO GET", "CARA DAPAT" },
            { "GOT IT", "MENGERTI" },
            { "SEASON 1  •  REWARD TRACK PREVIEW", "MUSIM 1  •  PRATINJAU HADIAH" },
            { "Season rewards are on the way. Check back after the next update!", "Hadiah musim sedang disiapkan. Nantikan di update berikutnya!" },
            { "Complete missions to earn XP and unlock rewards level by level.", "Selesaikan misi untuk kumpulkan XP dan buka hadiah tiap level." },
            // --- TIM RRBY roles & jobdesks ---
            { "UI/UX • GAME FLOW", "UI/UX • ALUR GAME" },
            { "UI/UX & FLOW", "UI/UX & ALUR" },
            { "PROJECT MANAGER", "KETUA TIM / PM" },
            { "ALL-ROUND HELPER", "HELPER SEMUA DIVISI" },
            { "SOUND DESIGNER", "DESAINER SUARA" },
            { "Designs UI/UX, menus, and overall game flow", "Mendesain UI/UX, menu, dan alur permainan" },
            { "Leads the team, GitHub workflow, and PR reviews", "Mengatur tim, alur GitHub, dan review Pull Request" },
            { "Supports every division (Unity, SFX, and polish)", "Membantu semua divisi (integrasi Unity, SFX, & polesan)" },
            { "Draws playable hero characters & combat animations", "Menggambar karakter Hero playable & animasi tempur" },
            { "Creates per-weapon hero sprites and full-body art", "Membuat sprite Hero per senjata dan art full-body" },
            { "Keeps 2D hero visual style consistent in gameplay", "Menjaga konsistensi gaya visual Hero di gameplay" },
            { "Draws zombie enemies (Walker, Runner, Heavy) & Boss", "Menggambar musuh Zombie (Walker, Runner, Heavy) & Boss" },
            { "Creates zombie walk, attack, and death animations", "Membuat animasi gerak, serangan, dan kematian Zombie" },
            { "Polishes enemy visuals to match every mission map", "Memoles visual musuh agar serasi dengan tiap peta misi" },
            { "Designs weapon, zombie, item, and UI sound effects", "Merancang efek suara senjata, zombie, item, & tombol UI" },
            { "Produces background music (BGM) and win/lose jingles", "Menyiapkan musik latar (BGM) dan jingle menang/kalah" },
            { "Balances audio loudness and combat feedback in Unity", "Menyeimbangkan volume dan umpan balik audio di Unity" },
        };

        private static Dictionary<string, string> _idToEn;
        private static readonly Dictionary<int, float> ButtonLabelSizes = new Dictionary<int, float>();

        public static void SetLanguage(GameLanguage language)
        {
            Current = language;
        }

        public static string Tr(string english)
        {
            if (Current == GameLanguage.English || string.IsNullOrEmpty(english)) return english;
            return EnToId.TryGetValue(english, out string indonesian) ? indonesian : english;
        }

        public static string TrF(string englishFormat, params object[] args)
        {
            return string.Format(Tr(englishFormat), args);
        }

        /// <summary>
        /// Re-labels every text under root (inactive ones too) into the current language. Texts that code
        /// fills in at runtime are refreshed by their owners afterwards.
        /// </summary>
        public static void ApplyTo(Transform root)
        {
            if (root == null) return;
            if (_idToEn == null) BuildReverseTable();

            foreach (var tmp in root.GetComponentsInChildren<TextMeshProUGUI>(true))
            {
                string text = tmp.text;
                if (string.IsNullOrEmpty(text)) continue;

                string english = _idToEn.TryGetValue(text, out string original) ? original : text;
                string target = Tr(english);
                if (target != text) tmp.text = target;

                if (tmp.transform.parent != null && tmp.transform.parent.GetComponent<OutbreakButton>() != null)
                {
                    FitButtonLabel(tmp);
                }
            }
        }

        // Button labels shrink (never grow) to stay inside their button when a translation is longer
        private static void FitButtonLabel(TextMeshProUGUI tmp)
        {
            int id = tmp.GetInstanceID();
            if (!ButtonLabelSizes.TryGetValue(id, out float size))
            {
                size = tmp.fontSize;
                ButtonLabelSizes[id] = size;
            }
            tmp.enableAutoSizing = true;
            tmp.fontSizeMax = size;
            tmp.fontSizeMin = size * 0.55f;
            tmp.margin = new Vector4(10f, 0f, 10f, 0f);
        }

        private static void BuildReverseTable()
        {
            _idToEn = new Dictionary<string, string>();
            foreach (var pair in EnToId)
            {
                if (_idToEn.ContainsKey(pair.Value) || EnToId.ContainsKey(pair.Value))
                {
                    Debug.LogWarning($"[OutbreakUI] Indonesian text '{pair.Value}' is ambiguous; switching back to English may pick the wrong original.");
                    continue;
                }
                _idToEn[pair.Value] = pair.Key;
            }
        }
    }
}
