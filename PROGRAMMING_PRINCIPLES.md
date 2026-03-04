# Принципи програмування (Programming Principles) у проекті TireNET

У цьому файлі наведено опис дотримання ключових принципів розробки ПЗ на прикладі коду інформаційно-пошукової системи авто.

## 1. Single Responsibility Principle (SRP) — Принцип єдиного обов'язку
**Опис:** Клас має виконувати лише одну логічну функцію.
**Приклад:** - [Rate.cs](https://github.com/YaroslavMelnykztu/TireNET/blob/main/TireNet/data/Rate.cs#L12) — цей клас відповідає виключно за взаємодію з зовнішнім API НБУ для отримання курсу валют. Він не займається збереженням даних чи відображенням інтерфейсу.
- [Person.cs](https://github.com/YaroslavMelnykztu/TireNET/blob/main/TireNet/data/Person.cs#L14) — модель даних, що описує виключно сутність користувача.

## 2. Open/Closed Principle (OCP) — Принцип відкритості/закритості
**Опис:** Сутності мають бути відкриті для розширення, але закриті для змін.
**Приклад:** - [Vehicle.cs](https://github.com/YaroslavMelnykztu/TireNET/blob/main/TireNet/data/Vehicle.cs#L33) — Базовий абстрактний клас дозволяє додавати нові типи транспорту через наслідування, не змінюючи логіку вже існуючих класів.

## 3. Liskov Substitution Principle (LSP) — Принцип підстановки Лісков
**Опис:** Об'єкти підкласів повинні бути взаємозамінними з об'єктами базових класів.
**Приклад:** - [MainWindow.xaml.cs](https://github.com/YaroslavMelnykztu/TireNET/blob/main/TireNet/UI/MainWindow.xaml.cs#L28) — Список `List<Vehicle> vehicles` містить об'єкти різних підкласів (`Car`, `ECar`, `Hybrid`). Програма коректно працює з ними через інтерфейс базового класу, наприклад, при виклику віртуальної властивості `TheTypeOfVehicle`.

## 4. Don't Repeat Yourself (DRY) — Не повторюйся
**Опис:** Винесення спільної логіки в базові класи для уникнення дублювання.
**Приклад:** - [Vehicle.cs](https://github.com/YaroslavMelnykztu/TireNET/blob/main/TireNet/data/Vehicle.cs#L35-L44) — Спільні поля, такі як `Brand`, `Model`, `Price`, оголошені один раз у базовому класі, що позбавляє необхідності дублювати їх у кожному типі авто.

## 5. Keep It Simple, Stupid (KISS) — Роби простіше
**Опис:** Уникнення зайвої складності.
**Приклад:** - [DataBase.cs](https://github.com/YaroslavMelnykztu/TireNET/blob/main/TireNet/data/DataBase.cs) — Використання SQLite та прямих SQL-запитів дозволяє системі працювати швидко, що є оптимальним для даного масштабу проекту.