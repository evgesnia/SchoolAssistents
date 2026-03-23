<?php

include "db.php";
header('Content-Type: application/json; charset=utf-8');
$response = [
    "status" => "error",
    "message" => "",
    "users" => [] 
];
$dt = $_POST;

if (!isset($dt['type']) || $dt['type'] !== 'get_students') {
    $response['message'] = 'Invalid request type';
    echo json_encode($response, JSON_UNESCAPED_UNICODE);
    exit;
}
try {
    
    $classroom = null;
if (isset($dt['classroom']) && trim($dt['classroom']) !== '') {
    $classroom = trim($dt['classroom']);
} elseif (isset($dt['teacher_id']) && is_numeric($dt['teacher_id'])) {
    $stmt = $db->prepare("SELECT classroom FROM datateachers WHERE teacherID = :tid LIMIT 1");
    $stmt->execute([':tid' => (int)$dt['teacher_id']]);
    $row = $stmt->fetch(PDO::FETCH_ASSOC);
    if ($row) $classroom = $row['classroom'];
} else {
    $response['message'] = 'No classroom or teacher_id provided';
    echo json_encode($response, JSON_UNESCAPED_UNICODE);
    exit;
}

if ($classroom === null) {
    $response['message'] = 'Classroom not found';
    echo json_encode($response, JSON_UNESCAPED_UNICODE);
    exit;
}

$sql = "SELECT
            u.login,
            r.point,
            DATE_FORMAT(r.data, '%d.%m') AS rating_data
        FROM
            users u
        INNER JOIN
            data d ON d.userID = u.id
        INNER JOIN
            rating r ON r.userID = u.id
        WHERE
            d.classroom = :classroom";

$stmt = $db->prepare($sql);
$stmt->execute([':classroom' => $classroom]);

$users_data = [];
while ($r = $stmt->fetch(PDO::FETCH_ASSOC)) {
    $users_data[] = [
        'login' => $r['login'],
        'point' => (int)$r['point'], 
        'rating_data' => $r['rating_data']
    ];
}

$response['status'] = 'ok';
$response['message'] = 'Found ' . count($users_data) . ' users with rating data';
$response['users'] = $users_data;
echo json_encode($response, JSON_UNESCAPED_UNICODE);

} catch (PDOException $e) {

    $response['message'] = 'Database error';
    error_log("DB error in teacher_get_students.php: " . $e->getMessage());
    echo json_encode($response, JSON_UNESCAPED_UNICODE);
}
?>
