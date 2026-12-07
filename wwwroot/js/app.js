const API = "/api/tasks";

const STATUS_LABELS = {
    New: "Новая",
    InProgress: "В работе",
    Done: "Выполнена",
};
const PRIORITY_LABELS = {
    Low: "Низкий",
    Medium: "Средний",
    High: "Высокий",
};

const tasksContainer = document.querySelector("#tasks");
const statusEl = document.querySelector("#status");

const createForm = document.querySelector("#create-form");
const createTitle = document.querySelector("#create-title");
const createDescription = document.querySelector("#create-description");
const createDueDate = document.querySelector("#create-due-date");
const createPriority = document.querySelector("#create-priority");
const createStatus = document.querySelector("#create-status");

const filterStatus = document.querySelector("#filter-status");
const filterPriority = document.querySelector("#filter-priority");
const searchInput = document.querySelector("#search");
const filterReset = document.querySelector("#filter-reset");

const editModal = document.querySelector("#edit-modal");
const editForm = document.querySelector("#edit-form");
const editCancel = document.querySelector("#edit-cancel");

function setStatus(message, isError = false) {
    statusEl.textContent = message;
    statusEl.classList.toggle("error", isError);
}

function formatDate(iso) {
    return new Date(iso + "T00:00:00").toLocaleDateString("ru-RU");
}

function isOverdue(task) {
    if (task.status === "Done") return false;
    const today = new Date().toISOString().slice(0, 10);
    return task.dueDate < today;
}

function createTaskCard(task) {
    const card = document.createElement("article");
    card.className = "task-card";
    if (isOverdue(task)) card.classList.add("overdue");

    const title = document.createElement("h3");
    title.textContent = task.title;
    card.appendChild(title);

    if (task.description) {
        const desc = document.createElement("p");
        desc.className = "description";
        desc.textContent = task.description;
        card.appendChild(desc);
    }

    const meta = document.createElement("div");
    meta.className = "meta";

    const due = document.createElement("span");
    due.className = "due";
    due.textContent = `Срок: ${formatDate(task.dueDate)}`;
    meta.appendChild(due);

    const prio = document.createElement("span");
    prio.className = `priority priority-${task.priority.toLowerCase()}`;
    prio.textContent = PRIORITY_LABELS[task.priority];
    meta.appendChild(prio);

    const st = document.createElement("span");
    st.className = `status status-${task.status.toLowerCase()}`;
    st.textContent = STATUS_LABELS[task.status];
    meta.appendChild(st);

    card.appendChild(meta);

    const actions = document.createElement("div");
    actions.className = "actions";

    const editBtn = document.createElement("button");
    editBtn.textContent = "Изменить";
    editBtn.addEventListener("click", () => openEditModal(task));
    actions.appendChild(editBtn);

    const deleteBtn = document.createElement("button");
    deleteBtn.textContent = "Удалить";
    deleteBtn.className = "danger";
    deleteBtn.addEventListener("click", () => deleteTask(task.id, task.title));
    actions.appendChild(deleteBtn);

    card.appendChild(actions);
    return card;
}

async function loadTasks() {
    setStatus("Загрузка…");
    try {
        const params = new URLSearchParams();
        if (filterStatus.value) params.append("status", filterStatus.value);
        if (filterPriority.value) params.append("priority", filterPriority.value);
        if (searchInput.value.trim()) params.append("search", searchInput.value.trim());

        const url = params.toString() ? `${API}?${params}` : API;
        const response = await fetch(url);
        if (!response.ok) throw new Error(`код ${response.status}`);

        const tasks = await response.json();
        tasksContainer.innerHTML = "";

        if (tasks.length === 0) {
            setStatus("Нет задач.");
            return;
        }
        for (const task of tasks) {
            tasksContainer.appendChild(createTaskCard(task));
        }
        setStatus(`Задач: ${tasks.length}`);
    } catch (err) {
        setStatus("Ошибка загрузки: " + err.message, true);
    }
}

async function createTask(event) {
    event.preventDefault();

    const input = {
        title: createTitle.value.trim(),
        description: createDescription.value.trim() || null,
        dueDate: createDueDate.value,
        priority: createPriority.value,
        status: createStatus.value,
    };

    if (!input.title) { alert("Введите название"); return; }
    if (!input.dueDate) { alert("Укажите срок"); return; }

    try {
        const response = await fetch(API, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(input),
        });

        if (!response.ok) {
            const problem = await response.json().catch(() => null);
            const msg = problem?.errors
                ? Object.values(problem.errors).flat().join(" ")
                : `код ${response.status}`;
            throw new Error(msg);
        }

        createForm.reset();
        createDueDate.value = new Date().toISOString().slice(0, 10);
        await loadTasks();
        setStatus("Задача создана.");
    } catch (err) {
        alert("Ошибка создания: " + err.message);
    }
}

async function deleteTask(id, title) {
    if (!confirm(`Удалить задачу «${title}»?`)) return;

    try {
        const response = await fetch(`${API}/${id}`, { method: "DELETE" });
        if (!response.ok && response.status !== 404) {
            throw new Error(`код ${response.status}`);
        }
        await loadTasks();
        setStatus(`Задача #${id} удалена.`);
    } catch (err) {
        setStatus("Ошибка удаления: " + err.message, true);
    }
}

function openEditModal(task) {
    document.querySelector("#edit-id").value = task.id;
    document.querySelector("#edit-title").value = task.title;
    document.querySelector("#edit-description").value = task.description ?? "";
    document.querySelector("#edit-due-date").value = task.dueDate;
    document.querySelector("#edit-priority").value = task.priority;
    document.querySelector("#edit-status").value = task.status;
    editModal.classList.remove("hidden");
}

function closeEditModal() {
    editModal.classList.add("hidden");
}

async function submitEdit(event) {
    event.preventDefault();

    const id = Number(document.querySelector("#edit-id").value);
    const input = {
        title: document.querySelector("#edit-title").value.trim(),
        description: document.querySelector("#edit-description").value.trim() || null,
        dueDate: document.querySelector("#edit-due-date").value,
        priority: document.querySelector("#edit-priority").value,
        status: document.querySelector("#edit-status").value,
    };

    if (!input.title) { alert("Введите название"); return; }
    if (!input.dueDate) { alert("Укажите срок"); return; }

    try {
        const response = await fetch(`${API}/${id}`, {
            method: "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(input),
        });

        if (response.status === 404) {
            setStatus(`Задача #${id} не найдена.`, true);
            closeEditModal();
            return;
        }
        if (!response.ok) {
            const problem = await response.json().catch(() => null);
            const msg = problem?.errors
                ? Object.values(problem.errors).flat().join(" ")
                : `код ${response.status}`;
            throw new Error(msg);
        }

        closeEditModal();
        await loadTasks();
        setStatus(`Задача #${id} обновлена.`);
    } catch (err) {
        alert("Ошибка сохранения: " + err.message);
    }
}

createForm.addEventListener("submit", createTask);
editForm.addEventListener("submit", submitEdit);
editCancel.addEventListener("click", closeEditModal);

filterStatus.addEventListener("change", loadTasks);
filterPriority.addEventListener("change", loadTasks);

let searchTimer;
searchInput.addEventListener("input", () => {
    clearTimeout(searchTimer);
    searchTimer = setTimeout(loadTasks, 300);
});

filterReset.addEventListener("click", () => {
    filterStatus.value = "";
    filterPriority.value = "";
    searchInput.value = "";
    loadTasks();
});

createDueDate.value = new Date().toISOString().slice(0, 10);
loadTasks();