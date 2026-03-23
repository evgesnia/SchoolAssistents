<?php
include "db.php";

header("Content-Type: application/json; charset=utf-8");

$response = array(
    "error" => array(
        "isError" => false,
        "errorText" => ""
    ),
    "items" => array()
);

// ---------- 1. Проверяем входные данные ----------
if (!isset($_POST['userID']) || !isset($_POST['classroom'])) {
    $response["error"]["isError"] = true;
    $response["error"]["errorText"] = "userID or classroom not provided";
    echo json_encode($response, JSON_UNESCAPED_UNICODE);
    exit;
}

$userID    = (int)$_POST['userID'];
$classroom = $_POST['classroom'];

try {
    // ---------- 2. Проверяем пользователя и класс ----------
    $stmt = $db->prepare("SELECT classroom FROM data WHERE userID = :uid");
    $stmt->execute([":uid" => $userID]);
    $dataRow = $stmt->fetch(PDO::FETCH_ASSOC);

    if (!$dataRow) {
        $response["error"]["isError"] = true;
        $response["error"]["errorText"] = "User data not found";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    if ($dataRow['classroom'] != $classroom) {
        $response["error"]["isError"] = true;
        $response["error"]["errorText"] = "Classroom mismatch";
        echo json_encode($response, JSON_UNESCAPED_UNICODE);
        exit;
    }

    // ---------- 3. Берём задания ----------
    $sql = "
        SELECT 
            c.idtest          AS idtest,
            c.ex              AS ex,
            c.opisanie        AS opisanie,
            c.id              AS id_createtest,   -- <=== добавили
            s.object          AS object,
            s.statysTest      AS statysTest
        FROM createtest c
        INNER JOIN scheduledtest s 
            ON s.id_createtest = c.id
            AND s.id_user = :uid
        WHERE c.class = :classroom
        ORDER BY c.idtest, c.id
    ";

    $stmt = $db->prepare($sql);
    $stmt->execute([
        ":classroom" => $classroom,
        ":uid"       => $userID
    ]);

    $rows = $stmt->fetchAll(PDO::FETCH_ASSOC);

    // ---------- 4. Группируем по idtest ----------
    $grouped = [];

    foreach ($rows as $row) {
    $idtest = $row['idtest'];

    if (!isset($grouped[$idtest])) {
        $grouped[$idtest] = [
            "idtest"       => $idtest,
            "id_createtest"=> $row['id_createtest'],  // <=== сохраняем
            "opisanie"     => [],
            "object"       => $row['object'],
            "statysTest"   => $row['statysTest'],
        ];
    }

    $opisanieValue = trim($row['opisanie']);
    if ($opisanieValue !== "" && !in_array($opisanieValue, $grouped[$idtest]["opisanie"], true)) {
        $grouped[$idtest]["opisanie"][] = $opisanieValue;
    }
}

    // ---------- 5. Подготовка к отправке ----------
    $items = [];
    foreach ($grouped as $g) {
        $opisanieStr = implode(". ", $g["opisanie"]);

        $statusValue = (string)$g["statysTest"];
        if ($statusValue === "0") {
            $statusText = "Не выполнено";
        } elseif ($statusValue === "1") {
            $statusText = "Выполнено";
        } else {
            $statusText = $statusValue;
        }

        $items[] = [
            "idtest"        => (int)$g["idtest"],
            "id_createtest" => (int)$g["id_createtest"],
            "opisanie"      => $opisanieStr,
            "object"        => $g["object"],
            "statysTest"    => $statusText,
        ];
    }

    $response["items"] = $items;

} catch (PDOException $e) {
    $response["error"]["isError"] = true;
    $response["error"]["errorText"] = "DB error: " . $e->getMessage();
}

echo json_encode($response, JSON_UNESCAPED_UNICODE);