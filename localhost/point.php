<?php
include "db.php";

header("Content-Type: application/json; charset=utf-8");

$response = array(
    "error" => array(
        "isError"   => false,
        "errorText" => ""
    ),
    "items" => array()
);

// ---------- 1. Проверяем входные данные ----------
if (!isset($_POST['userID'])) {
    $response["error"]["isError"]   = true;
    $response["error"]["errorText"] = "userID not provided";
    echo json_encode($response, JSON_UNESCAPED_UNICODE);
    exit;
}

$userID = (int)$_POST['userID'];
file_put_contents(
    'points_log.txt',
    date('Y-m-d H:i:s') . " userID={$userID}\n",
    FILE_APPEND
);
try {
    // ---------- 2. Проверка существования пользователя ----------
    $stmt = $db->prepare("SELECT userID FROM data WHERE userID = :uid");
    $stmt->execute([":uid" => $userID]);
    $userRow = $stmt->fetch(PDO::FETCH_ASSOC);

    if (!$userRow) {
        $response["error"]["isError"]   = true;
        $response["error"]["errorText"] = "User data not found";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    // ---------- 3. Логируем ----------
    file_put_contents(
        'points_log.txt',
        date('Y-m-d H:i:s') . " userID={$userID}\n",
        FILE_APPEND
    );

    if ($userID <= 0) {
        $response["error"]["isError"]   = true;
        $response["error"]["errorText"] = "userID обязателен";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    // ---------- 4. Получаем ответы пользователя ----------
    $sql = "
        SELECT 
            c.idtest       AS idtest,
            s.answer       AS userAnswer,
            c.trueAnswer   AS trueAnswer,
            s.data         AS sData,
            s.object       AS sObject
        FROM scheduledtest s
        JOIN createtest c ON c.id = s.id_createtest
        WHERE s.id_user    = :uid
          AND s.statysTest = 1
    ";

    $stmt = $db->prepare($sql);
    $stmt->execute([":uid" => $userID]);

    $testsData = [];

    while ($row = $stmt->fetch(PDO::FETCH_ASSOC)) {
        $idtest = (int)$row['idtest'];

        if (!isset($testsData[$idtest])) {
            $testsData[$idtest] = [
                'total'      => 0,
                'correct'    => 0,
                'lastData'   => null,
                'lastObject' => null,
            ];
        }

        $testsData[$idtest]['total']++;

        $userAns = trim(mb_strtolower((string)$row['userAnswer']));
        $trueAns = trim(mb_strtolower((string)$row['trueAnswer']));

        if ($userAns === $trueAns) {
            $testsData[$idtest]['correct']++;
        }

        $curDate = $row['sData'];
        if ($testsData[$idtest]['lastData'] === null || $curDate > $testsData[$idtest]['lastData']) {
            $testsData[$idtest]['lastData']   = $curDate;
            $testsData[$idtest]['lastObject'] = $row['sObject'];
        }
    }

    if (empty($testsData)) {
        $response["error"]["isError"]   = true;
        $response["error"]["errorText"] = "Для данного пользователя нет завершённых тестов (statysTest = 1)";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    // ---------- 5. Считаем оценки и пишем в pointsusers ----------
    $items = [];

    foreach ($testsData as $idtest => $data) {
        $total   = $data['total'];
        $correct = $data['correct'];
        if ($total == 0) {
            continue;
        }

        $percent = ($correct / $total) * 100;

        if ($percent >= 85) {
            $point = 5;
        } elseif ($percent >= 65) {
            $point = 4;
        } elseif ($percent >= 40) {
            $point = 3;
        } else {
            $point = 2;
        }

        $dateFromScheduled   = $data['lastData']   ?: date('Y-m-d');
        $objectFromScheduled = $data['lastObject'] ?: '';

        // Проверка существования записи
        $stmtCheck = $db->prepare("
            SELECT id 
            FROM pointsusers 
            WHERE idtest = ? AND id_user = ?
        ");
        $stmtCheck->execute([$idtest, $userID]);
        $existing = $stmtCheck->fetch(PDO::FETCH_ASSOC);

        if ($existing) {
            $stmtUpdate = $db->prepare("
                UPDATE pointsusers
                SET point = ?, data = ?, object = ?
                WHERE id = ?
            ");
            $stmtUpdate->execute([
                $point,
                $dateFromScheduled,
                $objectFromScheduled,
                $existing['id']
            ]);
        } else {
            $stmtInsert = $db->prepare("
                INSERT INTO pointsusers (idtest, data, id_user, point, object)
                VALUES (?, ?, ?, ?, ?)
            ");
            $stmtInsert->execute([
                $idtest,
                $dateFromScheduled,
                $userID,
                $point,
                $objectFromScheduled
            ]);
        }

        $items[] = [
            "idtest"  => (int)$idtest,
            "total"   => (int)$total,
            "correct" => (int)$correct,
            "percent" => round($percent, 2),
            "point"   => (int)$point,
            "date"    => $dateFromScheduled,
            "object"  => $objectFromScheduled
        ];
    }

    $response["items"] = $items;

} catch (PDOException $e) {
    $response["error"]["isError"]   = true;
    $response["error"]["errorText"] = "DB error: " . $e->getMessage();
}

echo json_encode($response, JSON_UNESCAPED_UNICODE);