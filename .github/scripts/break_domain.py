"""Частина 3: по черзі ламає код Domain у робочій копії, запускає тести й повертає код."""
import pathlib
import re
import subprocess

BOOK, SERVICE = "Domain/Book.cs", "Domain/LibraryService.cs"
BREAKS = [
    ("01", BOOK, "if (AvailableCopies == 0)", "if (false)"),
    ("02", BOOK, "if (AvailableCopies == TotalCopies)", "if (false)"),
    ("03", BOOK, "AvailableCopies++;", ""),
    ("04", BOOK, "if (copies < 1)", "if (copies < 0)"),
    ("05", BOOK, "if (AvailableCopies == 0)", "if (AvailableCopies <= 1)"),
    ("06", BOOK, "AvailableCopies = copies;", "AvailableCopies = Math.Min(copies, 5);"),
    ("07", SERVICE, "if (!user.BorrowedIsbns.Contains(isbn))", "if (false)"),
    ("08", SERVICE, "book.Borrow();", "user.BorrowedIsbns.Add(isbn); book.Borrow(); user.BorrowedIsbns.Remove(isbn);"),
    ("09", SERVICE, "book.Borrow();", ""),
    ("10", SERVICE, "user.BorrowedIsbns.Remove(isbn);", ""),
    ("11", SERVICE, "user.BorrowedIsbns.Add(isbn);", "if (book.AvailableCopies > 0) user.BorrowedIsbns.Add(isbn);"),
]

out = pathlib.Path("results/breaks")
out.mkdir(parents=True, exist_ok=True)
summary = []

for number, name, old, new in BREAKS:
    path = pathlib.Path(name)
    original = path.read_bytes()
    text = original.decode("utf-8")
    assert text.count(old) == 1, (number, text.count(old))
    try:
        path.write_bytes(text.replace(old, new).encode("utf-8"))
        run = subprocess.run(["dotnet", "test", "Library Book Borrowing System.sln", "--logger", "console;verbosity=normal"],
                             capture_output=True, text=True)
    finally:
        path.write_bytes(original)
    log = run.stdout + run.stderr
    (out / f"{number}.txt").write_text(log, encoding="utf-8")
    failed = sorted(set(re.findall(r"^\s*Failed \S*\.(\w+)", log, re.M)))
    built = "error CS" not in log
    summary.append(f"{number} | {name} | {old} -> {new or '(видалено)'} | "
                   f"{', '.join(failed) if built else 'НЕ СКОМПІЛЬОВАНО'}")

(out / "summary.txt").write_text("\n".join(summary) + "\n", encoding="utf-8")
print("\n".join(summary))
