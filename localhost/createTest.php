<?php
include 'db.php'; // $db — PDO

$rows = [
    [5, 'Натуральные числа', 1, 'Математика'],
    [5, 'Разложение числа на простые множители', 2, 'Математика'],
    [5, 'Прямоугольный параллелепипед. Определение, свойства', 3, 'Математика'],
    [5, 'Десятичные дроби', 4, 'Математика'],
    [5, 'Морфология. Имя существительное', 5, 'Русский язык'],
    [5, 'Морфология. Имя прилагательное', 6, 'Русский язык'],
    [5, 'Морфология. Глагол', 7, 'Русский язык'],
    [5, 'Синтаксис. Пунктуация', 8, 'Русский язык'],
    [5, 'Древняя Греция', 5, 'История'],
    [5, 'Земледельцы и скотоводы первобытного общества', 6, 'История'],
    [5, 'Древний Восток', 7, 'История'],
    [5, 'Древний Рим', 8, 'История'],
];

$rows1 = [
    ['Вычисли: 67+25+33', '125', '', 'Переместительный и сочетательный законы сложения'],
    ['7*8=55', 'нет', 'да', 'Определи, верно ли равенство'],
    ['Вычисли сумму: 345+15', '360', '', 'Сложение натуральных чисел в столбик'],
    ['Выполни сложение чисел 2345 и 2568 и запиши ответ', '4913', '', 'Сложение четырёхзначных чисел'],
];
$rows2 = [
    ['Верно ли что: число 5 - делитель 46?', 'да', '', 'Верно ли, что одно число будет делителем другого числа?'],
    ['Не выполняя вычислений, определи, какому числу кратно данное произведение: 29*39', '3', '', 'Определи число, которому кратно произведение'],
    ['В одном пакете было 15 орехов, а в другом 30. Определи можно ли эти орехи поделить поровну мжду 5 друзьями?', 'да', '', 'Делимость суммы на число'],
    ['Выбери натуральное значение х от (1 до 3), чтобы разность 68-х не делилась на 2', '2', '', ' Выбери число, чтобы сумма или разность делились на какое-то число'],
];
$rows3 = [
    ['На подарок, упакованный в коробку формы прямоугольного параллелепипеда, было решено наклеить золотистые звёздочки.
Всего было приготовлено 24 звёздочек. Сколько звёздочек будет наклеено на одну грань, если на каждой грани
одинаковое число звёздочек?
(В ответ запиши только число.)', '4', '', 'Грани прямоугольного параллелепипеда'],
    ['Известно, что длина одного ребра куба равна 11 см,
определи сумму длин всех рёбер.', '132', '', 'Рёбра куба'],
    ['Подарок упакован в коробку, которая имеет форму прямоугольного параллелепипеда.
Длина двух сторон грани основания - 9 см и 12 см, длина бокового ребра коробки - 14 см.
Определи необходимую длину ленты для упаковки, если на завязывание банта уйдёт 33 см ленты.', '131', '', 'Подарочная упаковка'],
    ['Известно, что сумма длин всех рёбер куба равна 180 см,
определи длину одного ребра.', '15', '', 'Рёбра куба'],
];
$rows4 = [
    ['Запиши десятичную дробь короче:
69,03000.', '69,03', '', 'Короткая запись десятичной дроби'],
    ['Какая из точек - М(1,3) или P(1,7) - лежит на координатной прямой левее?
Ответ: на координатной прямой левее лежит точка (запиши только букву, используй латинскую раскладку)', 'М', '', 'Сравнение координат точек (десятые)'],
    ['Вычисли сумму:
0,3 + 0,6=', '0,9', '', 'Сложение десятичных дробей'],
    ['Вычисли разность:
21 - 1,3 =', '19,7', '', ' Вычитание целого числа и десятичной дроби'],
];

// Запрос для test
$sqlTest = "INSERT INTO `test` (`class`, `opisanie`, `number`, `object`) VALUES (:class, :opisanie, :number, :object)";
// Запрос для exercise
$sqlEx   = "INSERT INTO `exercise` (`idEx`, `ex`, `trueAnswer`, `falseAnswer`, `name`) VALUES (:idEx, :ex, :trueAnswer, :falseAnswer, :name)";

try {
    $db->beginTransaction();

    $stmtTest = $db->prepare($sqlTest);
    $stmtEx   = $db->prepare($sqlEx);

    if (!$stmtTest || !$stmtEx) {
        $err = $db->errorInfo();
        throw new Exception("Prepare failed: " . ($err[2] ?? 'unknown error'));
    }

    foreach ($rows as $r) {
        $class = (int)$r[0];
        $opisanie = (string)$r[1];
        $number = (int)$r[2];
        $object = (string)$r[3];

        $stmtTest->bindValue(':class', $class, PDO::PARAM_INT);
        $stmtTest->bindValue(':opisanie', $opisanie, PDO::PARAM_STR);
        $stmtTest->bindValue(':number', $number, PDO::PARAM_INT);
        $stmtTest->bindValue(':object', $object, PDO::PARAM_STR);

        if (!$stmtTest->execute()) {
            $err = $stmtTest->errorInfo();
            throw new Exception("Insert test failed: " . ($err[2] ?? 'unknown error'));
        }

        // id добавленного теста
        $idEx = (int)$db->lastInsertId();
        echo "Inserted test ID: $idEx\n";

        if ($number === 1) {
            foreach ($rows1 as $r1) {
                $ex = (string)$r1[0];
                $trueAnswer = (string)$r1[1];
                $falseAnswer = (string)$r1[2];
                $name = (string)$r1[3];

                $stmtEx->bindValue(':idEx', $idEx, PDO::PARAM_INT);
                $stmtEx->bindValue(':ex', $ex, PDO::PARAM_STR);
                $stmtEx->bindValue(':trueAnswer', $trueAnswer, PDO::PARAM_STR);
                $stmtEx->bindValue(':falseAnswer', $falseAnswer, PDO::PARAM_STR);
                $stmtEx->bindValue(':name', $name, PDO::PARAM_STR);

                if (!$stmtEx->execute()) {
                    $err = $stmtEx->errorInfo();
                    throw new Exception("Insert exercise failed: " . ($err[2] ?? 'unknown error'));
                }

                echo "Inserted exercise for test $idEx, inserted ID: " . $db->lastInsertId() . "\n";
            }
        }
        if ($number === 3) {
            foreach ($rows3 as $r3) {
                $ex = (string)$r3[0];
                $trueAnswer = (string)$r3[1];
                $falseAnswer = (string)$r3[2];
                $name = (string)$r3[3];

                $stmtEx->bindValue(':idEx', $idEx, PDO::PARAM_INT);
                $stmtEx->bindValue(':ex', $ex, PDO::PARAM_STR);
                $stmtEx->bindValue(':trueAnswer', $trueAnswer, PDO::PARAM_STR);
                $stmtEx->bindValue(':falseAnswer', $falseAnswer, PDO::PARAM_STR);
                $stmtEx->bindValue(':name', $name, PDO::PARAM_STR);

                if (!$stmtEx->execute()) {
                    $err = $stmtEx->errorInfo();
                    throw new Exception("Insert exercise failed: " . ($err[2] ?? 'unknown error'));
                }

                echo "Inserted exercise for test $idEx, inserted ID: " . $db->lastInsertId() . "\n";
            }
        }
         if ($number === 2) {
            foreach ($rows2 as $r2) {
                $ex = (string)$r2[0];
                $trueAnswer = (string)$r2[1];
                $falseAnswer = (string)$r2[2];
                $name = (string)$r2[3];

                $stmtEx->bindValue(':idEx', $idEx, PDO::PARAM_INT);
                $stmtEx->bindValue(':ex', $ex, PDO::PARAM_STR);
                $stmtEx->bindValue(':trueAnswer', $trueAnswer, PDO::PARAM_STR);
                $stmtEx->bindValue(':falseAnswer', $falseAnswer, PDO::PARAM_STR);
                $stmtEx->bindValue(':name', $name, PDO::PARAM_STR);

                if (!$stmtEx->execute()) {
                    $err = $stmtEx->errorInfo();
                    throw new Exception("Insert exercise failed: " . ($err[2] ?? 'unknown error'));
                }

                echo "Inserted exercise for test $idEx, inserted ID: " . $db->lastInsertId() . "\n";
            }
        }
        if ($number === 4) {
            foreach ($rows4 as $r4) {
                $ex = (string)$r4[0];
                $trueAnswer = (string)$r4[1];
                $falseAnswer = (string)$r4[2];
                $name = (string)$r4[3];

                $stmtEx->bindValue(':idEx', $idEx, PDO::PARAM_INT);
                $stmtEx->bindValue(':ex', $ex, PDO::PARAM_STR);
                $stmtEx->bindValue(':trueAnswer', $trueAnswer, PDO::PARAM_STR);
                $stmtEx->bindValue(':falseAnswer', $falseAnswer, PDO::PARAM_STR);
                $stmtEx->bindValue(':name', $name, PDO::PARAM_STR);

                if (!$stmtEx->execute()) {
                    $err = $stmtEx->errorInfo();
                    throw new Exception("Insert exercise failed: " . ($err[2] ?? 'unknown error'));
                }

                echo "Inserted exercise for test $idEx, inserted ID: " . $db->lastInsertId() . "\n";
            }
        }
    }

    $db->commit();
} catch (Exception $e) {
    if ($db->inTransaction()) {
        $db->rollBack();
    }
    die("Error: " . $e->getMessage());
}