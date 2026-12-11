DROP DATABASE IF EXISTS bookstore;
CREATE DATABASE bookstore CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE bookstore;

-- 1. Справочники

-- Авторы книг
CREATE TABLE authors (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    bio TEXT,
    birth_year INT,
    country VARCHAR(100)
);

-- Издательства
CREATE TABLE publishers (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    country VARCHAR(100),
    website VARCHAR(200)
);

-- Жанры/категории
CREATE TABLE categories (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(100) NOT NULL UNIQUE,
    parent_id INT NULL,
    FOREIGN KEY (parent_id) REFERENCES categories(id) ON DELETE SET NULL
);

-- Форматы книг
CREATE TABLE formats (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(50) NOT NULL UNIQUE
);

-- 2. Книги

CREATE TABLE books (
    id INT AUTO_INCREMENT PRIMARY KEY,
    title VARCHAR(255) NOT NULL,
    isbn VARCHAR(20) UNIQUE,
    author_id INT NOT NULL,
    publisher_id INT,
    format_id INT,
    year_published INT,
    pages INT,
    weight DECIMAL(6,2) NULL,
    price DECIMAL(10, 2) NOT NULL,
    old_price DECIMAL(10, 2) NULL,
    cover_image VARCHAR(255),
    description TEXT,
    rating_avg DECIMAL(2,1) DEFAULT 0,
    rating_count INT DEFAULT 0,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (author_id) REFERENCES authors(id) ON DELETE CASCADE,
    FOREIGN KEY (publisher_id) REFERENCES publishers(id) ON DELETE SET NULL,
    FOREIGN KEY (format_id) REFERENCES formats(id) ON DELETE SET NULL
);

-- Связь книг с жанрами (многие-ко-многим)
CREATE TABLE book_categories (
    book_id INT NOT NULL,
    category_id INT NOT NULL,
    PRIMARY KEY (book_id, category_id),
    FOREIGN KEY (book_id) REFERENCES books(id) ON DELETE CASCADE,
    FOREIGN KEY (category_id) REFERENCES categories(id) ON DELETE CASCADE
);

-- 3. ТОЧКИ ВЫДАЧИ (4 магазина)

CREATE TABLE stores (
    id INT AUTO_INCREMENT PRIMARY KEY,
    name VARCHAR(150) NOT NULL,
    address VARCHAR(255) NOT NULL,
    phone VARCHAR(20),
    work_hours VARCHAR(100),
    is_active BOOLEAN DEFAULT TRUE
);

-- Наличие книг в каждой точке выдачи
CREATE TABLE store_inventory (
    store_id INT NOT NULL,
    book_id INT NOT NULL,
    quantity INT NOT NULL DEFAULT 0,
    PRIMARY KEY (store_id, book_id),
    FOREIGN KEY (store_id) REFERENCES stores(id) ON DELETE CASCADE,
    FOREIGN KEY (book_id) REFERENCES books(id) ON DELETE CASCADE
);

-- 4. Пользователи

CREATE TABLE users (
    id INT AUTO_INCREMENT PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    nickname VARCHAR(100) NOT NULL UNIQUE,
    phone VARCHAR(20),
    avatar VARCHAR(50) DEFAULT 'avatar1.png',
    role ENUM('customer', 'admin') DEFAULT 'customer',
    is_active BOOLEAN DEFAULT TRUE,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    last_login TIMESTAMP NULL
);

-- 5. Корзина

CREATE TABLE carts (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL UNIQUE,
    store_id INT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (store_id) REFERENCES stores(id) ON DELETE CASCADE
);

CREATE TABLE cart_items (
    id INT AUTO_INCREMENT PRIMARY KEY,
    cart_id INT NOT NULL,
    book_id INT NOT NULL,
    quantity INT NOT NULL DEFAULT 1,
    added_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (cart_id) REFERENCES carts(id) ON DELETE CASCADE,
    FOREIGN KEY (book_id) REFERENCES books(id) ON DELETE CASCADE,
    UNIQUE KEY (cart_id, book_id)
);

-- 6. Бронирование

CREATE TABLE reservations (
    id INT AUTO_INCREMENT PRIMARY KEY,
    user_id INT NOT NULL,
    store_id INT NOT NULL,
    reservation_date TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    status ENUM('pending', 'confirmed', 'ready', 'issued', 'cancelled', 'expired') DEFAULT 'pending',
    total_amount DECIMAL(10, 2) NOT NULL,
    comment TEXT,
    expires_at TIMESTAMP NULL,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    FOREIGN KEY (store_id) REFERENCES stores(id) ON DELETE CASCADE
);

CREATE TABLE reservation_items (
    id INT AUTO_INCREMENT PRIMARY KEY,
    reservation_id INT NOT NULL,
    book_id INT NOT NULL,
    quantity INT NOT NULL DEFAULT 1,
    price DECIMAL(10, 2) NOT NULL,
    FOREIGN KEY (reservation_id) REFERENCES reservations(id) ON DELETE CASCADE,
    FOREIGN KEY (book_id) REFERENCES books(id) ON DELETE CASCADE
);

-- 7. Отзывы

CREATE TABLE reviews (
    id INT AUTO_INCREMENT PRIMARY KEY,
    book_id INT NOT NULL,
    user_id INT NOT NULL,
    rating TINYINT NOT NULL CHECK (rating BETWEEN 1 AND 5),
    title VARCHAR(200),
    text TEXT,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    is_approved BOOLEAN DEFAULT FALSE,
    FOREIGN KEY (book_id) REFERENCES books(id) ON DELETE CASCADE,
    FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE CASCADE,
    UNIQUE KEY (book_id, user_id)
);

-- Данные

-- Авторы
INSERT INTO authors (name, bio, birth_year, country) VALUES
('Фёдор Достоевский', 'Русский писатель, мыслитель, философ', 1821, 'Россия'),
('Лев Толстой', 'Русский писатель', 1828, 'Россия'),
('Джордж Оруэлл', 'Английский писатель, журналист', 1903, 'Великобритания'),
('Габриэль Гарсиа Маркес', 'Колумбийский писатель, лауреат Нобелевской премии', 1927, 'Колумбия'),
('Агата Кристи', 'Английская писательница, королева детектива', 1890, 'Великобритания'),
('Стивен Кинг', 'Американский писатель, мастер ужасов', 1947, 'США'),
('Джоан Роулинг', 'Британская писательница, автор Гарри Поттера', 1965, 'Великобритания'),
('Харуки Мураками', 'Японский писатель', 1949, 'Япония'),
('Пауло Коэльо', 'Бразильский писатель', 1947, 'Бразилия'),
('Рэй Брэдбери', 'Американский писатель-фантаст', 1920, 'США');
('Сьюзен Коллинз', 'Американская писательница', 1962, 'США');

-- Издательства
INSERT INTO publishers (name, country, website) VALUES
('АСТ', 'Россия', 'ast.ru'),
('Эксмо', 'Россия', 'eksmo.ru'),
('РОСМЭН', 'Россия', 'rosman.ru');

-- Жанры
INSERT INTO categories (name, parent_id) VALUES
('Художественная литература', NULL),
('Классика', 1),
('Роман', 1),
('Фантастика', 1),
('Фэнтези', 1),
('Детектив', 1),
('Ужасы', 1),
('Философия', 1),
('Антиутопия', 4);

-- Форматы
INSERT INTO formats (name) VALUES
('Твёрдая обложка'),
('Мягкая обложка');

-- 4 точки выдачи
INSERT INTO stores (name, address, phone, work_hours) VALUES
('Филиал на Ульяновской', 'ул. Ульяновская, 2', '+7 (495) 111-11-11', 'Пн-Вс 9:00-21:00'),
('Филиал на Арбачино', 'ул. Арбачино, 15', '+7 (495) 222-22-22', 'Пн-Вс 9:00-21:00'),
('ТЦ "Венера"', 'пр. Технологов', '+7 (495) 333-33-33', 'Пн-Вс 9:00-21:00'),
('Филиал на Мартовской', 'ул. Мартовская, 9а', '+7 (495) 444-44-44', 'Пн-Вс 9:00-21:00');

-- Книги 
INSERT INTO books (title, isbn, author_id, publisher_id, format_id, year_published, pages, weight, price, old_price, description, rating_avg, rating_count) VALUES
('Преступление и наказание', '978-5-17-001', 1, 1, 1, 1866, 672, 750.00, 450.00, 590.00, 'Психологический роман о студенте Раскольникове, совершившем убийство ради проверки своей теории.', 4.8, 1240),
('Война и мир', '978-5-17-002', 2, 2, 1, 1869, 1225, 1450.00, 890.00, NULL, 'Эпопея о жизни русского общества в эпоху наполеоновских войн.', 4.9, 2100),
('1984', '978-0-14-003', 3, 3, 2, 1949, 328, 380.00, 380.00, 450.00, 'Антиутопия о тоталитарном обществе Большого Брата.', 4.7, 3500),
('Сто лет одиночества', '978-5-17-004', 4, 1, 2, 1967, 480, 520.00, 520.00, NULL, 'Роман в стиле магического реализма о семье Буэндиа.', 4.6, 890),
('Убийство в Восточном экспрессе', '978-5-69-005', 5, 2, 2, 1934, 256, 290.00, 320.00, 400.00, 'Классический детектив с Эркюлем Пуаро.', 4.5, 1560),
('Оно', '978-5-17-006', 6, 1, 1, 1986, 1138, 1200.00, 750.00, NULL, 'Роман ужасов о клоуне Пеннивайзе.', 4.4, 2300),
('Гарри Поттер и философский камень', '978-5-69-007', 7, 1, 1, 1997, 432, 480.00, 550.00, NULL, 'Первая книга о мальчике-волшебнике.', 4.9, 5600),
('Норвежский лес', '978-5-17-008', 8, 1, 2, 1987, 384, 420.00, 420.00, 500.00, 'Роман о любви и потере.', 4.3, 780),
('Алхимик', '978-5-17-009', 9, 1, 2, 1988, 208, 230.00, 290.00, NULL, 'Философская притча о поиске своего предназначения.', 4.2, 4200),
('451 градус по Фаренгейту', '978-0-14-010', 10, 3, 2, 1953, 256, 310.00, 350.00, 420.00, 'Антиутопия о мире, где запрещены книги.', 4.6, 1890),
('Мастер и Маргарита', '978-5-17-011', 1, 1, 1, 1967, 480, 560.00, 480.00, NULL, 'Мистический роман о дьяволе в Москве.', 4.9, 3100),
('Анна Каренина', '978-5-17-012', 2, 2, 2, 1877, 864, 980.00, 650.00, 780.00, 'Роман о любви и обществе.', 4.7, 1450);
('Рассвет жатвы', '978-5-17-013', 6, 1, 1, 2020, 384, 450.00, 550.00, 650.00, 'Захватывающий роман о постапокалиптическом мире, где человечество борется за выживание после глобальной катастрофы.', 4.5, 320);

-- Связи книг с жанрами
INSERT INTO book_categories (book_id, category_id) VALUES
(1, 2), (1, 3), (1, 8),
(2, 2), (2, 3),
(3, 9), (3, 8),
(4, 2), (4, 3),
(5, 6),
(6, 7),
(7, 5),
(8, 3),
(9, 8),
(10, 9),
(11, 2), (11, 3),
(12, 2), (12, 3);
(13, 4), (13, 9);

-- Наличие в точках выдачи (разное в каждом магазине!)
INSERT INTO store_inventory (store_id, book_id, quantity) VALUES
(1, 1, 10), (1, 2, 5), (1, 3, 20), (1, 4, 8), (1, 5, 15),
(1, 6, 3), (1, 7, 30), (1, 8, 12), (1, 9, 40), (1, 10, 18),
(1, 11, 7), (1, 12, 6), (1, 13, 15)
(2, 1, 5), (2, 2, 3), (2, 3, 10), (2, 4, 4), (2, 5, 8),
(2, 7, 15), (2, 8, 6), (2, 9, 20), (2, 12, 3), (2, 13, 8)
(3, 3, 25), (3, 7, 50), (3, 9, 30), (3, 10, 15), (3, 13, 20)
(4, 1, 4), (4, 2, 2), (4, 4, 3), (4, 11, 5), (4, 12, 2); (4, 13, 5)

-- Тестовые пользователи (пароль: 12345, хэш SHA256)
INSERT INTO users (username, password_hash, nickname, phone, avatar) VALUES
('admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Администратор', '+7 (495) 000-00-01', 'avatar1.png'),
('test', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Книголюб_2024', '+7 (495) 000-00-02', 'avatar2.png');
