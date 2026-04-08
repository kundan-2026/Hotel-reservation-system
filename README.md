# 🏨 Hotel Reservation System (UiPath RPA Project)

## 📌 Project Overview
This project is an end-to-end RPA solution built using UiPath to automate hotel reservation processing. It reads booking emails, extracts data from invoices, manages queues, updates booking files, and handles exceptions efficiently.

The system supports multiple providers and ensures smooth automation with proper logging, error handling, and folder management.

---

## 🚀 Key Features

### 📧 Email Processing
- Reads emails from Inbox via Orchestrator
- Identifies booking type based on subject:
  - "Booking Confirmed" → Confirmation
  - "Booking Cancelled" → Cancellation
- Supported Providers:
  - MakeMyTrip
  - Agoda
  - Booking.com
  - IXIGO

---

### 📄 Data Extraction
Extracts data from PDF attachments or email body:
- Guest Name  
- Arrival Date  
- Departure Date (calculated if missing)  
- Booking Reference  
- Room Rate (from mapping file or default 110 GBP)  
- Room Type  
- Property Name  
- Booking Type  

---

### 🧠 Business Logic
- MakeMyTrip → Single booking per guest (multiple nights allowed)
- Other providers → Multiple bookings supported
- Room rate fallback using mapping file
- Weekend/Holiday → 10% additional charge
- Tuesday, Wednesday, Thursday → 10% discount

---

### 📊 Queue Management
- Adds extracted data to Orchestrator Queue
- Prevents duplicate bookings
- Efficient transaction handling

---

### 📂 Booking File Update
- Updates property-specific Excel files
- Data stored in arrival date sheet
- Constraints:
  - Maximum 10 reservations per day
  - Additional bookings moved to Waitlisted

---

### 🔁 Waitlist Logic
- Waitlisted bookings retried up to 2 times
- If retry exceeds 2 → moved to Manual Processing

---

### 📁 Folder Management

| Scenario | Folder |
|---------|--------|
| Successful Processing | Processed |
| Failure | Failed |
| Waitlisted | Waitlisted |
| Retry > 2 | Manual Processing |

---

### ⚠️ Error Handling
- Missing data → Business Exception
- Past arrival date → Failure
- All failures:
  - Logged with reason
  - Moved to Failed folder

---

### 📜 Logging
- Uses proper log levels:
  - Info
  - Warning
  - Error
- Maintains execution trace for debugging

---

### 🧱 Project Structure
- Follows Centelli Coding Standards
- Organized workflows and folder structure
- Flowchart-based design approach

---

## 🔗 Orchestrator Integration
- Email data fetched via Orchestrator
- Invoice formats managed centrally
- Queue-based processing for scalability

---

## 🔄 Cancellation Handling
- Cancellation emails are processed automatically
- Booking is identified using reference ID
- Corresponding reservation is updated or removed

---

## 🛠️ Tech Stack
- UiPath Studio
- UiPath Orchestrator
- Excel Automation
- PDF Data Extraction
  
---

## 💡 Future Improvements
- AI-based invoice parsing
- Real-time dashboard
- API integration with hotel systems

---

## ⭐ Conclusion
This project demonstrates a complete real-world RPA workflow including:
- Email automation
- Data extraction
- Business logic implementation
- Queue processing
- Exception handling
