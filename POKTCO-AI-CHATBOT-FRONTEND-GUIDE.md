# 🤖 Poktco AI ChatBot - Frontend Integration Guide

> **Version:** 1.0  
> **Last Updated:** May 2026  
> **Hub Endpoint:** `/chatHub`  
> **REST Base:** `/api/Chatbot`

---

## 📋 Table of Contents

1. [Overview](#overview)
2. [REST API Endpoints](#rest-api-endpoints)
3. [SignalR Real-Time Chat](#signalr-real-time-chat)
4. [Frontend Integration Example](#frontend-integration-example)
5. [Multi-Language Support](#multi-language-support)
6. [Quick Replies System](#quick-replies-system)
7. [Admin Panel Integration](#admin-panel-integration)
8. [Error Handling](#error-handling)
9. [Full Request/Response Examples](#full-requestresponse-examples)

---

## Overview

The AI ChatBot is a smart shopping assistant integrated into Poktco. It supports:

- **🌐 Bilingual**: Arabic & English (auto-detects language)
- **🔌 Dual Mode**: REST API + SignalR real-time
- **🛍️ Smart**: Understands products, prices, categories, brands, orders, store info
- **💬 Real-time**: Typing indicators, read receipts, admin handover
- **🔐 Secure**: JWT auth for user-specific features

---

## REST API Endpoints

### 1. Send Message (Main Chat)

```
POST /api/Chatbot/SendMessage
```

**Auth:** Optional (JWT) — if authenticated, order tracking works.

**Request Body:**
```json
{
  "message": "Do you have gaming headphones?",
  "sessionId": "abc123",           // optional - generated if not provided
  "conversationId": null           // optional - for continuing a conversation
}
```

**Response:**
```json
{
  "statusCode": 200,
  "message": "Success",
  "data": {
    "message": "🎧 Here are some products...",
    "language": "ar",
    "intentType": 1,
    "products": [
      {
        "id": 5,
        "name": "Gaming Headphones X1",
        "slug": "gaming-headphones-x1",
        "price": 299.00,
        "discountedPrice": 249.00,
        "imageUrl": "/Images/Products/xxx.webp",
        "rating": 4.5,
        "stockQuantity": 15,
        "categoryName": "Electronics",
        "brandName": "Razer",
        "soldCount": 120
      }
    ],
    "categories": null,
    "brands": null,
    "orderInfo": null,
    "storeInfo": null,
    "quickReplies": [
      { "text": "🛍️ Browse products", "intent": "products" },
      { "text": "🔥 Special offers", "intent": "offers" }
    ],
    "shouldHandover": false,
    "timestamp": "2026-05-08T12:00:00Z"
  }
}
```

**Intent Types (intentType):**
| Value | Type | Description |
|-------|------|-------------|
| 0 | Greeting | Welcome messages |
| 1 | ProductSearch | Product search results |
| 2 | PriceQuery | Price-related |
| 3 | CategoryQuery | Category listings |
| 4 | BrandQuery | Brand listings |
| 5 | DiscountQuery | Offers & discounts |
| 6 | BestSelling | Top selling products |
| 7 | NewArrivals | New products |
| 8 | StockCheck | Availability |
| 9 | OrderStatus | Order tracking |
| 10 | ShippingInfo | Delivery info |
| 11 | ReturnPolicy | Return policy |
| 12 | RefundPolicy | Refund policy |
| 13 | PaymentMethods | Payment options |
| 14 | StoreHours | Working hours |
| 15 | StoreContact | Contact info |
| 16 | StoreLocation | Store address |
| 17 | SocialMedia | Social links |
| 18 | Recommendation | AI recommendations |
| 19 | CartHelp | Cart assistance |
| 20 | FavoriteHelp | Wishlist help |
| 21 | CompareProducts | Product comparison |
| 22 | Farewell | Goodbye messages |
| 23 | HandoverToAdmin | Human agent request |
| 24 | Unknown | Unrecognized query |
| 25 | Help | Available commands |

---

### 2. Search Products

```
GET /api/Chatbot/SearchProducts
```

**Query Params:**
| Param | Type | Required |
|-------|------|----------|
| `query` | string | ✅ |
| `minPrice` | decimal | ❌ |
| `maxPrice` | decimal | ❌ |

**Example:**  
`GET /api/Chatbot/SearchProducts?query=gaming&maxPrice=500`

**Response:** Returns `ChatbotResponseDto` with `products` array.

---

### 3. Get Categories

```
GET /api/Chatbot/GetCategories
```

**Response:**
```json
{
  "data": {
    "categories": [
      { "id": 1, "name": "Electronics", "productCount": 45 },
      { "id": 2, "name": "Fashion", "productCount": 120 }
    ]
  }
}
```

---

### 4. Get Brands

```
GET /api/Chatbot/GetBrands
```

**Response:** Same structure as categories but with `brands` array.

---

### 5. Get Store Info

```
GET /api/Chatbot/GetStoreInfo
```

**Response:**
```json
{
  "data": {
    "storeInfo": {
      "workingHours": "Sun-Thu 9AM-10PM | Fri 2PM-10PM | Sat 9AM-10PM",
      "address": "Saudi Arabia",
      "phone": "0599999999",
      "email": "info@poktco.com",
      "whatsApp": "0599999999",
      "facebook": "facebook.com/poktco",
      "instagram": "instagram.com/poktco",
      "tikTok": "tiktok.com/@poktco",
      "shippingPolicy": "Delivery to all regions in 3-7 days...",
      "returnPolicy": "Returns within 14 days..."
    }
  }
}
```

---

### 6. Get Recommendations

```
GET /api/Chatbot/GetRecommendations
```

**Auth:** Optional (JWT) — uses favorites for personalized recommendations.  
**Auth:** Anonymous — returns top-rated products.

---

### 7. Get Order Status (JWT Required)

```
GET /api/Chatbot/GetOrderStatus/{orderId}
```

**Headers:** `Authorization: Bearer <token>`  
**Note:** Only returns orders belonging to the authenticated user.

---

### 8. Get Conversation History (JWT Required)

```
GET /api/Chatbot/GetConversations?page=1&pageSize=10
```

**Headers:** `Authorization: Bearer <token>`  
**Returns:** List of user's past conversations.

---

### 9. Get Conversation Messages (JWT Required)

```
GET /api/Chatbot/GetConversationMessages/{conversationId}
```

**Headers:** `Authorization: Bearer <token>`  
**Returns:** All messages in a specific conversation.

---

### 10. Admin Endpoints (JWT + Admin Role Required)

```
GET  /api/Chatbot/Admin/GetActiveConversations?page=1&pageSize=20
GET  /api/Chatbot/Admin/GetUnreadCount
POST /api/Chatbot/Admin/CloseConversation/{conversationId}
```

---

## SignalR Real-Time Chat

### Connection

```javascript
// Browser JavaScript
const connection = new signalR.HubConnectionBuilder()
  .withUrl("https://yourdomain.com/chatHub", {
    accessTokenFactory: () => jwtToken  // optional - for authenticated users
  })
  .withAutomaticReconnect()
  .build();
```

**Query params supported:**
| Param | Description |
|-------|-------------|
| `sessionId` | Optional session identifier (generated if omitted) |

---

### Client → Server Methods

#### 1. Send Message

```javascript
await connection.invoke("SendMessage", "What are your best laptops?", null);
```

**Parameters:**
| Param | Type | Required |
|-------|------|----------|
| `message` | string | ✅ |
| `conversationId` | string (null) | ❌ |

#### 2. Typing Indicator

```javascript
await connection.invoke("Typing", true);   // user is typing
await connection.invoke("Typing", false);  // user stopped typing
```

#### 3. Mark as Read

```javascript
await connection.invoke("MarkAsRead", 123);  // conversationId
```

#### 4. Admin Methods

```javascript
// Join admin monitoring group
await connection.invoke("JoinAdminGroup");

// Admin sends reply
await connection.invoke("AdminSendMessage", 123, "Hello, how can I help?");

// Admin closes conversation
await connection.invoke("AdminCloseConversation", 123);
```

---

### Server → Client Events

#### 1. Receive Bot Message

```javascript
connection.on("ReceiveBotMessage", (response) => {
  // response is ChatbotResponseDto
  // response.message - bot's text
  // response.products - product cards (if any)
  // response.categories - category cards (if any)
  // response.brands - brand cards (if any)
  // response.quickReplies - suggested actions
  // response.shouldHandover - boolean
});
```

#### 2. Conversation Created

```javascript
connection.on("ConversationCreated", (conversation) => {
  // conversation.id - save this for future messages
  // conversation.sessionId
});
```

#### 3. Admin Message

```javascript
connection.on("AdminMessage", (conversationId, message) => {
  // Live admin reply
});
```

#### 4. Conversation Closed

```javascript
connection.on("ConversationClosed", (conversationId) => {
  // Show "chat ended" UI
});
```

#### 5. Admin Events

```javascript
// New handover request
connection.on("NewHandoverRequest", (data) => {
  // data.userId, data.message, data.connectionId
});

// Unread count update
connection.on("UnreadCountUpdate", (count) => {
  // Update admin badge
});

// User activity
connection.on("UserTyping", (userId, isTyping) => {});
connection.on("UserDisconnected", (connectionId) => {});
connection.on("ConversationRead", (conversationId) => {});
connection.on("ActiveConversations", (conversations) => {});
```

---

## Frontend Integration Example

### React/Next.js Component (Simplified)

```tsx
import { HubConnectionBuilder, LogLevel } from "@microsoft/signalr";
import { useEffect, useState, useRef } from "react";

interface Message {
  id: string;
  text: string;
  sender: "user" | "bot";
  products?: Product[];
  quickReplies?: QuickReply[];
}

export default function ChatBotWidget({ jwtToken }: { jwtToken?: string }) {
  const [messages, setMessages] = useState<Message[]>([]);
  const [input, setInput] = useState("");
  const [isTyping, setIsTyping] = useState(false);
  const [conversationId, setConversationId] = useState<string | null>(null);
  const connectionRef = useRef<any>(null);

  useEffect(() => {
    const connection = new HubConnectionBuilder()
      .withUrl("/chatHub", {
        accessTokenFactory: () => jwtToken || "",
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Information)
      .build();

    connection.on("ReceiveBotMessage", (response) => {
      setIsTyping(false);
      setMessages((prev) => [
        ...prev,
        {
          id: Date.now().toString(),
          text: response.message,
          sender: "bot",
          products: response.products,
          quickReplies: response.quickReplies,
        },
      ]);
    });

    connection.on("ConversationCreated", (conv) => {
      setConversationId(conv.id.toString());
    });

    connection.on("AdminMessage", (convId, message) => {
      setMessages((prev) => [
        ...prev,
        { id: Date.now().toString(), text: message, sender: "bot" },
      ]);
    });

    connection.start().then(() => {
      setMessages([
        {
          id: "welcome",
          text: "Welcome to Poktco! How can I help you?",
          sender: "bot",
        },
      ]);
    });

    connectionRef.current = connection;

    return () => connection.stop();
  }, []);

  const sendMessage = async (text: string) => {
    if (!text.trim()) return;

    setMessages((prev) => [
      ...prev,
      { id: Date.now().toString(), text, sender: "user" },
    ]);
    setInput("");
    setIsTyping(true);

    await connectionRef.current?.invoke("SendMessage", text, conversationId);
  };

  return (
    <div className="chat-widget">
      <div className="messages">
        {messages.map((msg) => (
          <div key={msg.id} className={`message ${msg.sender}`}>
            <p>{msg.text}</p>

            {/* Product Cards */}
            {msg.products && msg.products.length > 0 && (
              <div className="product-carousel">
                {msg.products.map((p) => (
                  <div key={p.id} className="product-card" onClick={() => window.location.href=`/product/${p.slug}`}>
                    <img src={p.imageUrl || "/placeholder.png"} alt={p.name} />
                    <h4>{p.name}</h4>
                    <p className="price">
                      {p.discountedPrice ? (
                        <>
                          <span className="old">{p.price} SAR</span>
                          <span className="new">{p.discountedPrice} SAR</span>
                        </>
                      ) : (
                        <span>{p.price} SAR</span>
                      )}
                    </p>
                    {p.stockQuantity > 0
                      ? <span className="in-stock">In Stock</span>
                      : <span className="out-of-stock">Out of Stock</span>}
                  </div>
                ))}
              </div>
            )}

            {/* Categories / Brands */}
            {msg.quickReplies && msg.quickReplies.length > 0 && (
              <div className="quick-replies">
                {msg.quickReplies.map((qr, i) => (
                  <button key={i} onClick={() => sendMessage(qr.text)}>
                    {qr.text}
                  </button>
                ))}
              </div>
            )}
          </div>
        ))}

        {isTyping && <div className="typing">Bot is typing...</div>}
      </div>

      <div className="input-area">
        <input
          value={input}
          onChange={(e) => {
            setInput(e.target.value);
            connectionRef.current?.invoke("Typing", e.target.value.length > 0);
          }}
          onKeyPress={(e) => e.key === "Enter" && sendMessage(input)}
          placeholder="Type your question..."
        />
        <button onClick={() => sendMessage(input)}>Send</button>
      </div>
    </div>
  );
}
```

---

## Multi-Language Support

The chatbot auto-detects language. No special headers needed.

**Detection Logic:**
- If Arabic Unicode characters > English characters → response in Arabic
- Otherwise → response in English

**Mixed Language Example:**
- User: `مرحبا what products do you have?` → Bot detects Arabic → responds in Arabic

REST API Response includes `"language": "ar"` or `"language": "en"` in every response.

---

## Quick Replies System

Every response includes `quickReplies` — suggested actions for the user.

```json
{
  "quickReplies": [
    { "text": "🛍️ Browse products", "intent": "products" },
    { "text": "🔥 Special offers", "intent": "offers" },
    { "text": "🏆 Best sellers", "intent": "bestselling" }
  ]
}
```

**Implementation:**
- Display as clickable buttons/chips below the bot message
- On click, send the `text` value to `SendMessage` or the SignalR hub
- The `intent` field is informational (not required for sending)

---

## Admin Panel Integration

### Real-Time Monitor

Connect admin dashboard to SignalR hub with JWT token that has Admin role:

```javascript
const adminConnection = new signalR.HubConnectionBuilder()
  .withUrl("/chatHub", { accessTokenFactory: () => adminJwt })
  .build();

await adminConnection.invoke("JoinAdminGroup");
```

**Admin UI should show:**
1. Active conversations list (from REST or SignalR)
2. Unread count badge (live updates via `UnreadCountUpdate`)
3. Incoming handover requests (`NewHandoverRequest`)
4. Chat transcript viewer
5. Admin reply input
6. Close conversation button

### Admin REST Endpoints

```
GET  /api/Chatbot/Admin/GetActiveConversations  → List all active chats
GET  /api/Chatbot/Admin/GetUnreadCount          → Unread badge count
POST /api/Chatbot/Admin/CloseConversation/{id}  → End chat
```

---

## Error Handling

**Standard API Response Structure:**
```json
{
  "statusCode": 200,
  "message": "Success or error description",
  "data": null
}
```

**Status Codes:**
| Code | Meaning |
|------|---------|
| 200 | Success |
| 400 | Bad request (empty message, etc.) |
| 401 | Unauthorized (for protected endpoints) |
| 404 | Resource not found |
| 500 | Server error |

**SignalR Error Handling:**
```javascript
connection.onclose(async (error) => {
  console.error("SignalR disconnected", error);
  // Auto-reconnect is configured
  // Optionally show "Reconnecting..." UI
});
```

---

## Full Request/Response Examples

### Example 1: Product Search

**User:** "What are your best laptops?"  
**Language detected:** English  
**Response:**
```json
{
  "message": "I found these products:\n\n• Gaming Laptop Pro - $1299\n• Ultrabook Slim - $899\n\nClick on any product for more details.",
  "language": "en",
  "intentType": 1,
  "products": [
    { "id": 1, "name": "Gaming Laptop Pro", "price": 1299.00, "imageUrl": "...", "rating": 4.8 },
    { "id": 2, "name": "Ultrabook Slim", "price": 899.00, "imageUrl": "...", "rating": 4.5 }
  ],
  "quickReplies": [
    { "text": "🛍️ Browse products", "intent": "products" },
    { "text": "🔥 Special offers", "intent": "offers" }
  ]
}
```

### Example 2: Price Query in Arabic

**User:** "ارخص سماعة قيمنق تحت ٣٠٠ ريال"  
**Language detected:** Arabic  
**Response:**
```json
{
  "message": "إليك بعض المنتجات:\n\n• سماعة قيمنق X1 - 249 ريال (بدلاً من 299)\n\nالمدى السعري: 249.00 ريال",
  "language": "ar",
  "intentType": 2,
  "products": [...]
}
```

### Example 3: Store Info

**User:** "What is your WhatsApp number?"  
**Response:**
```json
{
  "message": "📞 Contact Information:\n\n📱 Phone: 0599999999\n📧 Email: info@poktco.com\n💬 WhatsApp: 0599999999",
  "language": "en",
  "intentType": 15,
  "storeInfo": {
    "phone": "0599999999",
    "email": "info@poktco.com",
    "whatsApp": "0599999999"
  },
  "quickReplies": [...]
}
```

### Example 4: Order Status (Authenticated)

**User:** "أين طلبي؟"  
**Response:**
```json
{
  "message": "📋 طلباتك الأخيرة:\n\nطلب #42 - Shipped - 599.00 ريال (08/05/2026)",
  "language": "ar",
  "intentType": 9,
  "orderInfo": {
    "orderId": 42,
    "status": "Shipped",
    "totalAmount": 599.00,
    "orderDate": "2026-05-08T10:30:00Z",
    "itemCount": 3
  }
}
```

---

## 🚀 Quick Start

### Step 1: Install SignalR Client

```bash
npm install @microsoft/signalr
# or
yarn add @microsoft/signalr
```

### Step 2: Connect to ChatHub

```ts
import * as signalR from "@microsoft/signalr";

const connection = new signalR.HubConnectionBuilder()
  .withUrl("https://your-api-domain.com/chatHub")
  .withAutomaticReconnect([0, 2000, 5000, 10000, 30000])
  .build();

connection.start().then(() => {
  console.log("Connected to Poktco AI ChatBot");
});
```

### Step 3: Send First Message

```ts
connection.invoke("SendMessage", "Hello! What products do you have?");
```

### Step 4: Handle Response

```ts
connection.on("ReceiveBotMessage", (response) => {
  displayBotMessage(response.message, response.products, response.quickReplies);
});
```

---

## 💡 Tips for Best UX

1. **Persist conversationId** in localStorage to continue chats across page refreshes
2. **Show quick replies** as action buttons for mobile-friendly interaction
3. **Display product cards** as horizontal scrollable carousel
4. **Animate bot typing** — show "..." animation while `isTyping` is true
5. **Collapse on mobile** — use a floating action button pattern
6. **Auto-scroll** to latest message
7. **Play notification sound** on new bot message when tab is inactive
8. **Store language preference** — if user switches to English, send all future messages in English

---

## 🧪 Testing URLs

| Environment | ChatHub URL | REST Base URL |
|-------------|------------|---------------|
| Local | `http://localhost:5000/chatHub` | `http://localhost:5000/api/Chatbot` |
| Production | `https://yourdomain.com/chatHub` | `https://yourdomain.com/api/Chatbot` |

---

*For questions or issues, contact the backend team.*
