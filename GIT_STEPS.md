# Git по кроках

Спочатку створи на GitHub порожній репозиторій Calculator (без README).
Команди виконуй у Git Bash у папці проєкту. Роби скриншот після кожного блоку.

## 1. Тімлід: Solution та інтерфейс
    git init -b main
    git add .gitignore Calculator.sln Calculator.Interfaces
    git commit -m "Тімлід: Solution та інтерфейс IOperation"
Увага: Solution уже містить усі чотири проєкти, тому до кроку 2 він не збереться.

    git remote add origin https://github.com/ТВІЙ_ЛОГІН/Calculator.git
    git push -u origin main

## 2. Розробник
    git switch -c developer
    git add Calculator.Core Calculator.App
    git commit -m "Розробник: реалізація операцій та консольний застосунок"
    git push -u origin developer

## 3. Тестувальник
    git switch -c tester
    git add Calculator.Tests GIT_КРОКИ.md
    git commit -m "Тестувальник: тести операцій"
    dotnet run --project Calculator.Tests
    git push -u origin tester
    git switch main
    git merge --no-ff tester -m "Злиття перевіреного функціоналу"
    git push

## 4. Навмисний конфлікт (пункт 7)
    git switch -c conflict-demo
    sed -i 's/Приклад: 2 + 3/Приклад: 4 * 5/' Calculator.App/Program.cs
    git commit -am "Зміна привітання в гілці"
    git switch main
    sed -i 's/Приклад: 2 + 3/Приклад: 8 - 1/' Calculator.App/Program.cs
    git commit -am "Інша зміна привітання в main"
    git merge conflict-demo
Заскринь повідомлення CONFLICT. Відкрий Calculator.App/Program.cs, залиш один варіант
рядка, видали позначки <<<<<<<, =======, >>>>>>>, потім:

    git commit -am "Вирішено конфлікт злиття"
    git push

## 5. Історія комітів для звіту
    git log --graph --oneline --all
