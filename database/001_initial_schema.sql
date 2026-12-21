CREATE TABLE IF NOT EXISTS users (
 id uuid PRIMARY KEY, username varchar(50) NOT NULL, password_hash text NOT NULL, created_at timestamptz NOT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS ix_users_username ON users(username);
CREATE TABLE IF NOT EXISTS applications (
 id uuid PRIMARY KEY, application_number varchar(50) NOT NULL, customer_name varchar(200) NOT NULL,
 product_code varchar(50) NOT NULL, premium numeric(18,2) NOT NULL, status varchar(20) NOT NULL,
 created_at timestamptz NOT NULL, updated_at timestamptz NOT NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS ix_applications_application_number ON applications(application_number);
CREATE INDEX IF NOT EXISTS ix_applications_status ON applications(status);
CREATE INDEX IF NOT EXISTS ix_applications_created_at ON applications(created_at);
CREATE TABLE IF NOT EXISTS application_images (
 id uuid PRIMARY KEY, application_id uuid NOT NULL REFERENCES applications(id) ON DELETE CASCADE,
 file_name varchar(255) NOT NULL, content_type varchar(100) NOT NULL, file_size bigint NOT NULL,
 image_data bytea NOT NULL, created_at timestamptz NOT NULL
);
CREATE INDEX IF NOT EXISTS ix_application_images_application_id ON application_images(application_id);
CREATE TABLE IF NOT EXISTS refresh_tokens (
 id uuid PRIMARY KEY, user_id uuid NOT NULL REFERENCES users(id) ON DELETE CASCADE,
 token_hash varchar(128) NOT NULL, expires_at timestamptz NOT NULL, created_at timestamptz NOT NULL, revoked_at timestamptz NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS ix_refresh_tokens_token_hash ON refresh_tokens(token_hash);
CREATE INDEX IF NOT EXISTS ix_refresh_tokens_user_id ON refresh_tokens(user_id);
