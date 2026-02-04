const API_URL = "http://localhost:5023/api/Admin";

const getAuthHeader = () => {
    const rawData = localStorage.getItem("user");
    if (!rawData) return {};

    try {
        const userData = JSON.parse(rawData);
        return {
            "Authorization": userData.token ? `Bearer ${userData.token}` : "",
            "Content-Type": "application/json"
        };
    } catch (e) {
        return {};
    }
};

export const api = {
    verifyAdmin: async () => {
        const response = await fetch(`${API_URL}/verify-admin`, {
            method: "GET",
            headers: getAuthHeader()
        });
        if (!response.ok) throw new Error("Verification failed");
        return response.json();
    },
    
    getAdminProducts: async (categoryName) => {
        const url = `${API_URL}/products?category=${encodeURIComponent(categoryName)}`;

        const response = await fetch(url, {
            method: "GET",
            headers: getAuthHeader() // Тут передається тільки токен
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(errorText || "Failed to fetch products");
        }
        return response.json();
    },
    updateProduct: async (id, productData) => {
        const response = await fetch(`${API_URL}/update-product/${id}`, {
            method: 'PUT',
            // Використовуємо уніфіковану функцію для отримання токена
            headers: getAuthHeader(),
            body: JSON.stringify(productData)
        });

        if (!response.ok) {
            const errorText = await response.text();
            console.error("Server error:", errorText);
            throw new Error(`Failed to update product: ${response.status}`);
        }
        return await response.json();
    },
    deleteProduct: async (id, category) => {
        // Додаємо категорію як Query Parameter
        const url = `${API_URL}/products/${id}?category=${encodeURIComponent(category)}`;

        const response = await fetch(url, {
            method: "DELETE",
            headers: getAuthHeader()
        });

        if (!response.ok) throw new Error("Видалення не вдалося");
        return response.json();
    },
    // Переконайтеся, що в api.js метод виглядає так:
    addProduct: async (productData) => {
        const formData = new FormData();
        formData.append('productName', productData.productName);
        formData.append('price', productData.price);
        formData.append('stock', productData.stock);
        formData.append('category', productData.category);
        formData.append('specifications', JSON.stringify(productData.specifications));
        formData.append('description', productData.description || "-");

        if (productData.images && productData.images.length > 0) {
            productData.images.forEach((file) => {
                formData.append('images', file); // Ключ має збігатися з параметром у C# (List<IFormFile> images)
            });
        }

        const auth = getAuthHeader();
        const headers = { ...auth };
        delete headers["Content-Type"]; // Це критично важливо!

        const response = await fetch(`${API_URL}/add-product`, {
            method: "POST",
            headers: headers,
            body: formData
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(errorText || "Failed to add product");
        }
        return response.json();
    },
    getAllOrders: async () => {
        const response = await fetch(`${API_URL}/orders`, {
            method: "GET",
            headers: getAuthHeader()
        });

        if (!response.ok) {
            const errorText = await response.text();
            throw new Error(errorText || "Failed to fetch orders");
        }
        // Оскільки сервер тепер повертає дані всередині StatusResult,
        // переконайтеся, що ви берете саме масив даних
        return response.json();
    },

    updateOrderStatus: async (orderId, newStatus) => {
        const response = await fetch(`${API_URL}/orders/${orderId}/status`, {
            method: "PATCH",
            headers: getAuthHeader(),
            // ПРАВИЛЬНО: загортаємо в об'єкт, як того очікує [FromBody] UpdateStatusRequest
            body: JSON.stringify({ status: newStatus })
        });

        if (!response.ok) throw new Error("Failed to update status");
        return response.json();
    }
};