CREATE TABLE users (
    id          uuid PRIMARY KEY,
    name        varchar(50)  NOT NULL,
    email       varchar(100) NOT NULL,
    created_at  timestamp    NOT NULL
);
CREATE UNIQUE INDEX uk_users_email ON users(email);

CREATE TABLE administrators (
    id          uuid PRIMARY KEY,
    name        varchar(50)  NOT NULL,
    email       varchar(100) NOT NULL,
    created_at  timestamp    NOT NULL
);
CREATE UNIQUE INDEX uk_administrators_email ON administrators(email);

CREATE TABLE movies (
    id                   uuid PRIMARY KEY,
    title                varchar(200) NOT NULL,
    description          text         NOT NULL,
    duration             int          NOT NULL,
    created_at           timestamp    NOT NULL,
    created_by_admin_id  uuid         NOT NULL,
    CONSTRAINT fk_movies_administrators
        FOREIGN KEY (created_by_admin_id) REFERENCES administrators(id) ON DELETE RESTRICT
);
CREATE INDEX idx_movies_created_by ON movies(created_by_admin_id);

CREATE TABLE halls (
    id           uuid PRIMARY KEY,
    name         varchar(50) NOT NULL,
    total_seats  int         NOT NULL
);

CREATE TABLE seats (
    id           uuid PRIMARY KEY,
    hall_id      uuid NOT NULL,
    row_number   int  NOT NULL,
    seat_number  int  NOT NULL,
    CONSTRAINT fk_seats_halls
        FOREIGN KEY (hall_id) REFERENCES halls(id) ON DELETE CASCADE
);
CREATE UNIQUE INDEX uk_seat_position ON seats(hall_id, row_number, seat_number);

CREATE TABLE sessions (
    id                   uuid PRIMARY KEY,
    movie_id             uuid        NOT NULL,
    hall_id              uuid        NOT NULL,
    start_time           timestamp   NOT NULL,
    status               varchar(20) NOT NULL,
    created_by_admin_id  uuid        NOT NULL,
    CONSTRAINT fk_sessions_movies
        FOREIGN KEY (movie_id) REFERENCES movies(id) ON DELETE RESTRICT,
    CONSTRAINT fk_sessions_halls
        FOREIGN KEY (hall_id) REFERENCES halls(id) ON DELETE RESTRICT,
    CONSTRAINT fk_sessions_administrators
        FOREIGN KEY (created_by_admin_id) REFERENCES administrators(id) ON DELETE RESTRICT
);
CREATE INDEX idx_sessions_movie         ON sessions(movie_id);
CREATE INDEX idx_sessions_hall          ON sessions(hall_id);
CREATE INDEX idx_sessions_start_time    ON sessions(start_time);
CREATE INDEX idx_sessions_created_by    ON sessions(created_by_admin_id);

CREATE TABLE bookings (
    id          uuid PRIMARY KEY,
    user_id     uuid        NOT NULL,
    session_id  uuid        NOT NULL,
    created_at  timestamp   NOT NULL,
    expires_at  timestamp   NOT NULL,
    status      varchar(20) NOT NULL,
    CONSTRAINT fk_bookings_users
        FOREIGN KEY (user_id) REFERENCES users(id) ON DELETE RESTRICT,
    CONSTRAINT fk_bookings_sessions
        FOREIGN KEY (session_id) REFERENCES sessions(id) ON DELETE RESTRICT
);
CREATE INDEX idx_bookings_user    ON bookings(user_id);
CREATE INDEX idx_bookings_session ON bookings(session_id);
CREATE INDEX idx_bookings_status  ON bookings(status);

CREATE TABLE booking_seats (
    id          uuid PRIMARY KEY,
    booking_id  uuid NOT NULL,
    seat_id     uuid NOT NULL,
    CONSTRAINT fk_booking_seats_bookings
        FOREIGN KEY (booking_id) REFERENCES bookings(id) ON DELETE CASCADE,
    CONSTRAINT fk_booking_seats_seats
        FOREIGN KEY (seat_id)    REFERENCES seats(id)    ON DELETE RESTRICT
);
CREATE UNIQUE INDEX uk_booking_seat ON booking_seats(booking_id, seat_id);
