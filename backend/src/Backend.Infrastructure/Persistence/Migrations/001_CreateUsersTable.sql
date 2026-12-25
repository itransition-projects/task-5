CREATE TABLE IF NOT EXISTS users (
    id  UUID PRIMARY KEY,
    name    VARCHAR(255)    NOT NULL,
    email   VARCHAR(320)    NOT NULL,
    password_hash   TEXT    NOT NULL,
    status  SMALLINT    NOT NULL,
    created_at  TIMESTAMPTZ  NOT NULL,
    last_login_at   TIMESTAMPTZ  NULL,
    email_verification_token    TEXT    NULL
);

CREATE UNIQUE INDEX IF NOT EXISTS ux_users_email_lower
    ON users (LOWER(email));

CREATE UNIQUE INDEX IF NOT EXISTS ux_users_email_verification_token
    ON users (email_verification_token)
    WHERE email_verification_token IS NOT NULL;

CREATE INDEX IF NOT EXISTS ix_users_last_login_at
    ON users (last_login_at DESC NULLS LAST);