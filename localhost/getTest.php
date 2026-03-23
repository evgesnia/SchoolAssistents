<?php
require 'db.php';
header('Content-Type: application/json; charset=utf-8');

try {
    $db->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);

    $sql = "
        SELECT 
            c.id AS id_createtest,
            c.idTeacher,
            c.class,
            d.objects,
            dt.userID
        FROM createtest c
        JOIN datateachers d 
              ON d.teacherID = c.idTeacher
        JOIN data dt
              ON dt.classroom = c.class
        LEFT JOIN scheduledTest s 
              ON s.id_createtest = c.id
             AND s.id_user = dt.userID
        WHERE s.id IS NULL
    ";

    $stmt = $db->query($sql);
    $rows = $stmt->fetchAll(PDO::FETCH_ASSOC);

    if (!$rows) {
        echo json_encode([
            'isError' => false,
            'message' => 'Новых записей нет'
        ], JSON_UNESCAPED_UNICODE);
        exit;
    }

    $insert = $db->prepare("
        INSERT INTO scheduledTest (
            id_createtest,
            statysTest,
            object,
            id_user,
            answer,
            data
        )
        VALUES (
            :id_createtest,
            :statysTest,
            :object,
            :id_user,
            :answer,
            NOW()
        )
    ");

    $db->beginTransaction();

    foreach ($rows as $row) {
        $insert->execute([
            ':id_createtest' => $row['id_createtest'],
            ':statysTest'    => 0,
            ':object'        => $row['objects'],
            ':id_user'       => $row['userID'],
            ':answer'        => '',
        ]);
    }

    $db->commit();

    echo json_encode([
        'isError' => false,
        'message' => 'scheduledTest обновлён',
        'count'   => count($rows)
    ], JSON_UNESCAPED_UNICODE);

} catch (PDOException $e) {
    if ($db->inTransaction()) {
        $db->rollBack();
    }
    echo json_encode([
        'isError'   => true,
        'errorText' => $e->getMessage()
    ], JSON_UNESCAPED_UNICODE);
}