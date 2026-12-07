CREATE TABLE IF NOT EXISTS tasks (
    id          INTEGER PRIMARY KEY AUTOINCREMENT,
    title       TEXT    NOT NULL,
    description TEXT,
    due_date    TEXT    NOT NULL,
    priority    TEXT    NOT NULL CHECK(priority IN ('Low', 'Medium', 'High')),
    status      TEXT    NOT NULL CHECK(status IN ('New', 'InProgress', 'Done')),
    created_at  TEXT    NOT NULL,
    updated_at  TEXT    NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_tasks_status   ON tasks(status);
CREATE INDEX IF NOT EXISTS idx_tasks_priority ON tasks(priority);
CREATE INDEX IF NOT EXISTS idx_tasks_due_date ON tasks(due_date);

INSERT INTO tasks (title, description, due_date, priority, status, created_at, updated_at)
VALUES
  ('Написать отчёт по ЛР6', 'Скриншоты + контрольные вопросы', '2026-12-10', 'High', 'InProgress', datetime('now'), datetime('now')),
  ('Купить продукты', NULL, '2026-12-07', 'Medium', 'New', datetime('now'), datetime('now')),
  ('Сделать ДЗ', NULL, '2026-12-06', 'High', 'Done', datetime('now'), datetime('now'));