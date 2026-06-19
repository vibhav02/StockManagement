import sqlite3

conn = sqlite3.connect('stockmanagement.db')
cursor = conn.cursor()

# Users table
print("=" * 70)
print("USERS TABLE")
print("=" * 70)
cursor.execute("PRAGMA table_info(Users)")
print("Columns:")
for col in cursor.fetchall():
    print(f"  {col[1]}: {col[2]}")

cursor.execute("SELECT * FROM Users")
print("\nData:")
for row in cursor.fetchall():
    print(f"  {row}")

# Products table
print("\n" + "=" * 70)
print("PRODUCTS TABLE")
print("=" * 70)
cursor.execute("PRAGMA table_info(Products)")
print("Columns:")
for col in cursor.fetchall():
    print(f"  {col[1]}: {col[2]}")

cursor.execute("SELECT * FROM Products")
print("\nData:")
for row in cursor.fetchall():
    print(f"  {row}")

conn.close()
