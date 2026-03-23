<?php
// get_test.php
header('Content-Type: application/json; charset=utf-8');

$user = "root";
$pass = "";
$dbname = "register_db";

try {
    $db = new PDO('mysql:host=localhost;dbname='.$dbname.';charset=utf8', $user, $pass);
    $db->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
} catch (PDOException $e) {
    echo json_encode(["status" => "error", "message" => "DB error: ".$e->getMessage()]);
    exit;
}

$idtest  = isset($_POST['idtest'])  ? intval($_POST['idtest'])  : 0;
$id_user = isset($_POST['id_user']) ? intval($_POST['id_user']) : 0;

if ($idtest <= 0 || $id_user <= 0) {
    echo json_encode(["status" => "error", "message" => "idtest or id_user is missing"]);
    exit;
}

$sql = "
SELECT 
    c.id              AS id_createtest,
    c.ex,
    c.opisanie,
    c.idtest,
    s.answer
FROM createtest c
LEFT JOIN scheduledtest s 
    ON s.id_createtest = c.id
   AND s.id_user = :id_user
WHERE c.idtest = :idtest
ORDER BY c.id ASC
";

$stmt = $db->prepare($sql);
$stmt->bindValue(':idtest', $idtest, PDO::PARAM_INT);
$stmt->bindValue(':id_user', $id_user, PDO::PARAM_INT);
$stmt->execute();

$rows = $stmt->fetchAll(PDO::FETCH_ASSOC);

if (!$rows) {
    echo json_encode(["status" => "ok", "tasks" => []]);
    exit;
}

$opisania = [];
foreach ($rows as $r) {
    if (!empty($r['opisanie'])) {
        $opisania[] = $r['opisanie'];
    }
}

$opisania = array_values(array_unique($opisania, SORT_STRING));
$opisanie_joined = implode(". ", $opisania);

$result = [
    "status"    => "ok",
    "opisanie"  => $opisanie_joined,
    "tasks"     => []
];

$result = [
    "status"    => "ok",
    "opisanie"  => $opisanie_joined,
    "tasks"     => []  
];

foreach ($rows as $r) {
    $result["tasks"][] = [
        "id_createtest" => (int)$r["id_createtest"],
        "ex"            => $r["ex"],
        "answer"        => $r["answer"] === null ? "" : $r["answer"]
    ];
}

echo json_encode($result, JSON_UNESCAPED_UNICODE);