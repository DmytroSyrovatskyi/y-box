const API_URL = "http://localhost:5023/api";

/**
 * Допоміжна функція для отримання заголовка авторизації.
 * Ваш контролер використовує метод GetTokenFromHeader(),
 * який очікує формат "Bearer {token}".
 */
const getAuthHeader = () => {
    const user = JSON.parse(localStorage.getItem("user"));
    return {
        "Content-Type": "application/json",
        "Authorization": user?.token ? `Bearer ${user.token}` : ""
    };
};

export const api = {
    // ============================================================
    // АВТЕНТИФІКАЦІЯ (AUTHENTICATION)
    // ============================================================

    login: async (credentials) => {
        // credentials: { email, password } -> LoginUserCommand
        const res = await fetch(`${API_URL}/users/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(credentials)
        });

        if (!res.ok) {
            const errorText = await res.text();
            throw new Error(errorText || "Login failed");
        }
        return res.json();
    },

    register: async (userData) => {
        // userData: { username, email, password, phoneNumber } -> RegisterUserCommand
        const res = await fetch(`${API_URL}/users/register`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(userData)
        });

        if (!res.ok) {
            const errorText = await res.text();
            throw new Error(errorText || "Registration failed");
        }
        return res.json();
    },

    // ============================================================
    // ПРОФІЛЬ КОРИСТУВАЧА (USER PROFILE)
    // ============================================================

    getUserProfile: async () => {
        const res = await fetch(`${API_URL}/users/profile`, {
            headers: getAuthHeader()
        });

        if (!res.ok) throw new Error("Failed to load profile");
        return res.json();
    },

    /**
     * Оновлення імені та номера телефону.
     * Відповідає методу ChangeNameNumberCommand (endpoint: changeInfo)
     */
    updateUserInfo: async (name, phone) => {
        const res = await fetch(`${API_URL}/users/changeInfo`, {
            method: "POST",
            headers: getAuthHeader(),
            body: JSON.stringify({
                Username: name,       // Назви мають збігатися з ChangeNameNumberCommand
                PhoneNumber: phone,
                Token: JSON.parse(localStorage.getItem("user"))?.token
            })
        });

        if (!res.ok) {
            const error = await res.json();
            throw new Error(error.Errors?.[0] || "Failed to update user info");
        }
        return res.json();
    },

    /**
     * Зміна пароля.
     * Відповідає ChangePasswordCommand
     */
    changePassword: async (passwordData) => {
        const res = await fetch(`${API_URL}/users/changePassword`, {
            method: "POST",
            headers: getAuthHeader(),
            body: JSON.stringify({
                OldPassword: passwordData.oldPassword,
                NewPassword: passwordData.newPassword,
                ConfirmPassword: passwordData.confirmPassword,
                Token: JSON.parse(localStorage.getItem("user"))?.token
            })
        });

        // Отримуємо JSON відповіді
        const result = await res.json();

        if (!res.ok) {
            // Дивимось в консоль: що ТАМ? (Errors, title, чи status)
            console.error("Server Error Detail:", result);

            // Якщо MediatR повертає помилки у полі "errors" (маленька буква) або "Errors"
            const serverErrors = result.errors || result.Errors;

            if (serverErrors) {
                // Перетворюємо об'єкт або масив помилок у рядок
                const errorMessage = typeof serverErrors === 'object'
                    ? Object.values(serverErrors).flat().join(", ")
                    : serverErrors;
                throw new Error(errorMessage);
            }

            throw new Error(result.title || "Failed to change password");
        }
        return result;
    },

    /**
     * Зміна Email.
     * Відповідає ChangeEmailCommand
     */
    changeEmail: async (newEmail) => {
        const res = await fetch(`${API_URL}/users/changeEmail`, {
            method: "POST",
            headers: getAuthHeader(),
            body: JSON.stringify({
                NewEmail: newEmail,
                Token: JSON.parse(localStorage.getItem("user"))?.token
            })
        });

        const result = await res.json();
        if (!res.ok) {
            throw new Error(result.Errors?.join(", ") || "Failed to change email");
        }
        return result;
    },

    /**
     * Видалення акаунта.
     */
    deleteAccount: async () => {
        const res = await fetch(`${API_URL}/users/deleteUser`, {
            method: "DELETE",
            headers: getAuthHeader()
        });

        if (!res.ok) throw new Error("Failed to delete account");
        return res.json();
    },

    // ============================================================
    // ЗАМОВЛЕННЯ (ORDERS)
    // ============================================================

    getOrders: async () => {
        const res = await fetch(`${API_URL}/users/orders`, {
            headers: getAuthHeader()
        });

        if (!res.ok) throw new Error("Failed to fetch orders");
        return res.json();
    },

    createOrder: async (orderData) => {
        const res = await fetch(`${API_URL}/users/createOrder`, {
            method: 'POST',
            headers: getAuthHeader(),
            body: JSON.stringify(orderData)
        });

        if (!res.ok) throw new Error("Failed to create order");
        return res.json();
    }
};