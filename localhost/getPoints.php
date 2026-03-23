<?php
header('Content-Type: application/json; charset=utf-8');

error_reporting(E_ALL);
ini_set('display_errors', 1);

$user   = "root";
$pass   = "";
$dbname = "register_db";
$host   = "localhost";

try {
    $db = new PDO("mysql:host=$host;dbname=$dbname;charset=utf8", $user, $pass);
    $db->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
} catch (PDOException $e) {
    echo json_encode([
        "error" => [
            "isError"   => true,
            "errorText" => "DB connect error: " . $e->getMessage()
        ]
    ], JSON_UNESCAPED_UNICODE);
    exit;
}

// --- ПОЛУЧАЕМ userID ИЗ POST ---
$userID = isset($_POST['userID']) ? intval($_POST['userID']) : 0;

if ($userID <= 0) {
    echo json_encode([
        "error" => [
            "isError"   => true,
            "errorText" => "userID not set or invalid"
        ]
    ], JSON_UNESCAPED_UNICODE);
    exit;
}

/*
    Структура таблицы pointsUsers:

    id        int(11)  PK
    idtest    int(11)
    data      date
    id_user   int(11)
    point     int(11) / float
    object    text
*/

$sql = "SELECT id, idtest, data, id_user, point, object
        FROM pointsUsers
        WHERE id_user = :uid
        ORDER BY object, data";

$stmt = $db->prepare($sql);
$stmt->bindValue(':uid', $userID, PDO::PARAM_INT);
$stmt->execute();
$rows = $stmt->fetchAll(PDO::FETCH_ASSOC);

if (!$rows) {
    echo json_encode([
        "error" => [
            "isError"   => false,
            "errorText" => ""
        ],
        "items" => []
    ], JSON_UNESCAPED_UNICODE);
    exit;
}

// 2) собираем данные по предметам + отдельным записям

$subjects = []; 

foreach ($rows as $r) {
    $subject = $r['object'];

    if (!isset($subjects[$subject])) {
        $subjects[$subject] = [
            "object"      => $subject,
            "avgPoint"    => 0,
            "totalPoints" => 0,
            "countPoints" => 0,
            "records"     => []   // список отдельных оценок
        ];
    }

    $subjects[$subject]["totalPoints"] += floatval($r['point']);
    $subjects[$subject]["countPoints"]++;

    $subjects[$subject]["records"][] = [
        "id"      => intval($r['id']),
        "idtest"  => intval($r['idtest']),
        "date"    => $r['data'],  // строка "YYYY-MM-DD"
        "point"   => floatval($r['point'])
    ];
}

// считаем среднее
foreach ($subjects as $sub => &$s) {
    if ($s["countPoints"] > 0) {
        $s["avgPoint"] = $s["totalPoints"] / $s["countPoints"];
    } else {
        $s["avgPoint"] = 0;
    }
}
unset($s);

$items = [];
foreach ($subjects as $subj) {
    $items[] = [
        "object"   => $subj["object"],
        "avgPoint" => $subj["avgPoint"],
        "records"  => $subj["records"]
    ];
}

echo json_encode([
    "error" => [
        "isError"   => false,
        "errorText" => ""
    ],
    "items" => $items
], JSON_UNESCAPED_UNICODE);