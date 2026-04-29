# 📋 HotelApp — Project Scan & Work Plan

## 🔍 สรุปสถานะโปรเจกต์ปัจจุบัน

### Stack
| ส่วน | เทคโนโลยี |
|------|-----------|
| Platform | **Windows Forms (.NET 10)** — Desktop App |
| Database | **MySQL / MariaDB** (localhost:3307, db: `hotel_management`) |
| ORM/Driver | **MySql.Data 9.6.0** |
| IDE | Visual Studio (`.slnx`) |

---

## 🗄️ Database Schema (8 ตาราง)

```
guest          → GuestID, FirstName, LastName, Phone, Email, ConsentAccepted
staff          → StaffID, FirstName, LastName, PasswordHash, IsActive, RoleID
role           → RoleID, RoleName, Description
room           → RoomID, Status, TypeID
roomtype       → TypeID, TypeName, PricePerNight, Capacity
reservation    → ResID, CheckInDate, CheckOutDate, ResStatus, CreatedAt, GuestID, StaffID, RoomID
payment        → PaymentID, PaymentDate, Amount, PaymentMethod, PaymentStatus, ResID
service        → ServiceID, ServiceName, Price, IsActive
reservation_has_service → ResID, ServiceID, OrderTime (junction table)
```

**ข้อมูลตัวอย่างในระบบ:**
- Guests: 6 คน
- Rooms: 4 ห้อง (Standard ฿800, Deluxe ฿1500, Suite ฿3500)
- Staff: 2 คน (Admin + Receptionist)
- Services: 3 บริการ (อาหารเช้า, ซักรีด, รถรับส่ง)
- Reservations: 2 รายการ

---

## 📁 Forms ที่มีอยู่แล้ว

| Form | สถานะ | ฟีเจอร์ |
|------|--------|---------|
| `MainDashboard` | ✅ มีแล้ว | Sidebar + pnlContent (ยังมีแค่ปุ่ม Guests) |
| `FormGuest` | ✅ มีแล้ว | แสดงตาราง Guest + ปุ่มเพิ่ม |
| `FormAddGuest` | ✅ มีแล้ว | Pop-up เพิ่ม Guest ใหม่ |
| `Form1` | ⚠️ ว่างเปล่า | ยังไม่ได้ใช้งาน |

---

## ⚠️ ปัญหาที่พบ

1. **Connection String ฝังตรงๆ** ใน `FormGuest.cs` และ `FormAddGuest.cs` — ควรแยกออกเป็น config กลาง
2. **ไม่มี Edit/Delete Guest** — FormGuest มีแค่ Add
3. **MainDashboard มีแค่ปุ่ม Guests** — ยังไม่มีปุ่มอื่นๆ (Reservation, Room, Staff, Payment ฯลฯ)
4. **หน้าตาแอปยังพื้นฐานมาก** — ใช้ `LightSteelBlue` และ `SlateGray` แบบ default

---

## 🗺️ แผนงานที่แนะนำ (เรียงลำดับความสำคัญ)

### Phase 1 — ฐานระบบ (ด่วน)
- [ ] **1.1** แยก Connection String ออกเป็น `DBConfig.cs` คลาสกลาง
- [ ] **1.2** ปรับ `MainDashboard` — เพิ่มปุ่ม menu ครบทุก module

### Phase 2 — CRUD ครบทุกโมดูล
- [ ] **2.1** Guest — เพิ่ม Edit + Delete
- [ ] **2.2** **FormRoom** — CRUD ห้องพัก + แสดงสถานะ (Available/Occupied/Maintenance)
- [ ] **2.3** **FormRoomType** — CRUD ประเภทห้อง + ราคา
- [ ] **2.4** **FormReservation** — CRUD การจอง (เลือก Guest + Room + วันที่)
- [ ] **2.5** **FormPayment** — บันทึกชำระเงิน + สถานะ
- [ ] **2.6** **FormService** — จัดการบริการเสริม
- [ ] **2.7** **FormStaff** — CRUD พนักงาน (Admin เท่านั้น)

### Phase 3 — ฟีเจอร์ขั้นสูง
- [ ] **3.1** Login Form — ตรวจสอบ Staff + Role-based access
- [ ] **3.2** Dashboard สรุป — ห้องว่าง / Reservation วันนี้ / รายได้เดือนนี้
- [ ] **3.3** ค้นหา / กรองข้อมูลใน DataGridView

### Phase 4 — UI/UX
- [ ] **4.1** ปรับ UI ให้สวยงาม (สี, Font, Icon)
- [ ] **4.2** Validation และ error handling ที่ดีขึ้น

---

## 🚀 แนะนำให้เริ่มต่อจากไหน?

**ขั้นตอนถัดไปที่แนะนำ:**
1. สร้าง `DBConfig.cs` — แก้ปัญหา Connection String ซ้ำ
2. เพิ่มปุ่ม menu ใน `MainDashboard` 
3. สร้าง `FormReservation` — เป็นหัวใจหลักของระบบโรงแรม

> [!NOTE]
> ดูภาพ UI screenshots ใน root folder: `dashboard.png`, `guests.png`, `reservation*.png` ฯลฯ เพื่อดูแนวทาง design ที่ต้องการ
