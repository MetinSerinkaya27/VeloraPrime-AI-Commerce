const express = require('express');
const mongoose = require('mongoose');
const bcrypt = require('bcryptjs');
const jwt = require('jsonwebtoken');
const cors = require('cors');
const User = require('./User'); // User.js dosyanın olduğu yeri doğru gösterdiğinden emin ol

const app = express();
app.use(express.json());
app.use(cors());

// --- AYARLAR ---
const PORT = 4000;
const MONGO_URI = 'mongodb://localhost:27017/VeloraAuthDb';
const JWT_SECRET = 'Velora_Gizli_Anahtari_Cok_Guclu_Olmalı_2025';

// --- MONGO BAĞLANTISI ---
mongoose.connect(MONGO_URI)
    .then(() => console.log('✅ MongoDB (Auth) Bağlandı!'))
    .catch(err => console.error('❌ Mongo Bağlantı Hatası:', err));

// --- 1. KAYIT OL (REGISTER) ---
app.post('/api/register', async (req, res) => {
    try {
        const { username, email, password, firstName, lastName } = req.body;

        // Validasyon: Eksik bilgi var mı?
        if (!username || !email || !password) {
            return res.status(400).json({ message: "Kullanıcı adı, email ve şifre zorunludur!" });
        }

        // Email kontrolü
        const existingUser = await User.findOne({ email });
        if (existingUser) {
            return res.status(400).json({ message: "Bu email adresi zaten kayıtlı!" });
        }

        // Kullanıcı adı kontrolü
        const existingUsername = await User.findOne({ username });
        if (existingUsername) {
            return res.status(400).json({ message: "Bu kullanıcı adı zaten alınmış!" });
        }

        // Şifreleme
        const hashedPassword = await bcrypt.hash(password, 10);

        // Kayıt
        const newUser = new User({
            username,
            email,
            password: hashedPassword,
            firstName,
            lastName
        });

        await newUser.save();
        
        console.log(`✅ Yeni kullanıcı kaydedildi: ${username}`);
        res.status(201).json({ message: "Kullanıcı başarıyla oluşturuldu!" });

    } catch (error) {
        // 🔥 HATA BURADA YAKALANIYOR VE LOGLANIYOR
        console.error("❌ REGISTER HATASI:", error);
        
        // Hatayı .NET tarafına da gönderiyoruz ki ekranda görelim
        res.status(500).json({ message: "Sunucu hatası oluştu", error: error.message });
    }
});

// --- 2. GİRİŞ YAP (LOGIN) ---
app.post('/api/login', async (req, res) => {
    try {
        const { email, password } = req.body;

        const user = await User.findOne({ email });
        if (!user) return res.status(404).json({ message: "Kullanıcı bulunamadı!" });

        const isMatch = await bcrypt.compare(password, user.password);
        if (!isMatch) return res.status(400).json({ message: "Hatalı şifre!" });

        const token = jwt.sign(
            { id: user._id, email: user.email, username: user.username },
            JWT_SECRET,
            { expiresIn: '1h' }
        );

        res.json({
            message: "Giriş başarılı!",
            token: token,
            user: {
                id: user._id,
                username: user.username,
                email: user.email,
                firstName: user.firstName,
                lastName: user.lastName
            }
        });

    } catch (error) {
        console.error("LOGIN HATASI:", error);
        res.status(500).json({ message: "Giriş hatası", error: error.message });
    }
});

// --- SUNUCUYU BAŞLAT ---
app.listen(PORT, () => {
    console.log(`🚀 Auth Service (Node.js) çalışıyor: http://localhost:${PORT}`);
});