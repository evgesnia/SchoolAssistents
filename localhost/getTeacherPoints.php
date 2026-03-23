<?php
header('Content-Type: application/json; charset=utf-8');

$user = "root";
$pass = "";
$dbname = "register_db";

try {
    $db = new PDO('mysql:host=localhost;dbname='.$dbname.';charset=utf8', $user, $pass);
    $db->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
} catch (PDOException $e) {
    echo json_encode([
        "error" => [ "isError" => true, "errorText" => "DB error: " . $e->getMessage() ]
    ]);
    exit;
}

if (!isset($_POST['teacherID'])) {
    echo json_encode([
        "error" => [ "isError" => true, "errorText" => "teacherID is required" ]
    ]);
    exit;
}

$teacherID = (int)$_POST['teacherID'];

// 1. Находим classroom учителя
$sqlClass = "SELECT classroom 
             FROM datateachers 
             WHERE teacherID = :tid 
             LIMIT 1";
$stmt = $db->prepare($sqlClass);
$stmt->execute([':tid' => $teacherID]);
$classRow = $stmt->fetch(PDO::FETCH_ASSOC);

if (!$classRow) {
    echo json_encode([
        "error" => [ "isError" => true, "errorText" => "Teacher not found" ]
    ]);
    exit;
}

$classroom = $classRow['classroom'];

// 2. Выбираем всех учеников этого класса, их логин и оценки
//    data.classroom = classroom учителя
//    data.userID = pointsusers.id_user = users.id
$sql = "
SELECT 
    d.userID AS userID,
    u.login AS login,
    pu.object AS object,
    pu.data AS date,
    pu.point AS point
FROM data d
JOIN users u       ON u.id = d.userID
JOIN pointsusers pu ON pu.id_user = d.userID
WHERE d.classroom = :classroom
ORDER BY u.login, pu.object, pu.data
";

$stmt = $db->prepare($sql);
$stmt->execute([':classroom' => $classroom]);

$rows = $stmt->fetchAll(PDO::FETCH_ASSOC);

// Если записей нет
if (!$rows || count($rows) == 0) {
    echo json_encode([
        "error" => [ "isError" => false, "errorText" => "" ],
        "items" => []
    ]);
    exit;
}


$grouped = []; 


foreach ($rows as $r) {
    $key = $r['userID'] . '|' . $r['login'] . '|' . $r['object'];

    if (!isset($grouped[$key])) {
        $grouped[$key] = [
            'userID'  => (int)$r['userID'],
            'login'   => $r['login'],
            'object'  => $r['object'],
            'records' => [],
            'sum'     => 0,
            'count'   => 0
        ];
    }

    $grouped[$key]['records'][] = [
        'date'  => $r['date'],
        'point' => (float)$r['point']
    ];

    $grouped[$key]['sum']   += (float)$r['point'];
    $grouped[$key]['count'] += 1;
}

$items = [];
foreach ($grouped as $g) {
    $avg = $g['count'] > 0 ? $g['sum'] / $g['count'] : 0;

    $items[] = [
        'userID' => $g['userID'],
        'login'  => $g['login'],
        'object' => $g['object'],
        'avgPoint' => $avg,
        'records'  => $g['records']
    ];
}

echo json_encode([
    "error" => [ "isError" => false, "errorText" => "" ],
    "items" => $items
], JSON_UNESCAPED_UNICODE);