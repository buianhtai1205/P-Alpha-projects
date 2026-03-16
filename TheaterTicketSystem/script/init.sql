-- =========================
-- CREATE TABLE: performances
-- =========================
CREATE TABLE performances (
    performance_id SERIAL PRIMARY KEY,
    play_name VARCHAR(200) NOT NULL,
    start_time TIMESTAMP NOT NULL,
    duration_minutes INT NOT NULL,
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- =========================
-- CREATE TABLE: bookings
-- =========================
CREATE TABLE bookings (
    booking_id SERIAL PRIMARY KEY,
    performance_id INT NOT NULL,
    customer_name VARCHAR(200) NOT NULL,
    seat_type VARCHAR(50) NOT NULL,
    ticket_quantity INT NOT NULL,
    total_price NUMERIC(10,2),
    created_at TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT fk_booking_performance
        FOREIGN KEY (performance_id)
        REFERENCES performances(performance_id)
        ON DELETE CASCADE
);

-- =========================
-- CREATE TABLE: seat_assignments
-- =========================
CREATE TABLE seat_assignments (
    seat_assignment_id SERIAL PRIMARY KEY,
    booking_id INT NOT NULL,
    performance_id INT NOT NULL,
    seat_row CHAR(1) NOT NULL,
    seat_number INT NOT NULL,

    CONSTRAINT fk_seat_booking
        FOREIGN KEY (booking_id)
        REFERENCES bookings(booking_id)
        ON DELETE CASCADE,

    CONSTRAINT fk_seat_performance
        FOREIGN KEY (performance_id)
        REFERENCES performances(performance_id)
        ON DELETE CASCADE,

    CONSTRAINT unique_seat_performance
        UNIQUE (performance_id, seat_row, seat_number)
);

-- =========================
-- SAMPLE DATA
-- =========================

INSERT INTO performances (play_name, start_time, duration_minutes)
VALUES
('Romeo and Juliet', '2026-04-01 19:00:00', 120),
('Hamlet', '2026-04-02 20:00:00', 150),
('Macbeth', '2026-04-03 18:30:00', 110);

INSERT INTO bookings (performance_id, customer_name, seat_type, ticket_quantity, total_price)
VALUES
(1, 'Nguyen Van A', 'VIP', 2, 200),
(1, 'Tran Thi B', 'Normal', 3, 150),
(2, 'Le Van C', 'Couple', 1, 120);

INSERT INTO seat_assignments (booking_id, performance_id, seat_row, seat_number)
VALUES
(1, 1, 'A', 1),
(1, 1, 'A', 2),
(2, 1, 'B', 1),
(2, 1, 'B', 2),
(2, 1, 'B', 3);
