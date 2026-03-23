<?php
// finish_test.php
include "db.php"; 

$idtest  = isset($_POST['idtest']) ? (int)$_POST['idtest'] : 0;
$id_user = isset($_POST['id_user']) ? (int)$_POST['id_user'] : 0;

if (!$idtest || !$id_user) {
    echo 'error: no ids';
    exit;
}

try {
    // 1. Найти все id_createtest (id из createtest) для этого idtest
    $sql_ids = "SELECT id FROM createtest WHERE idtest = :idtest";
    $stmt_ids = $db->prepare($sql_ids);
    $stmt_ids->execute([':idtest' => $idtest]);
    $ids = $stmt_ids->fetchAll(PDO::FETCH_COLUMN, 0);

    if (!$ids || count($ids) == 0) {
        echo 'error: no createtest';
        exit;
    }

    // 2. Проверить, что для КАЖДОГО id_createtest есть непустой answer у данного пользователя
    $placeholders = implode(',', array_fill(0, count($ids), '?'));

    $sql_check = "
        SELECT COUNT(*) AS filled_cnt
        FROM scheduledtest
        WHERE id_user = ?
          AND id_createtest IN ($placeholders)
          AND answer IS NOT NULL
          AND TRIM(answer) <> ''
    ";

    $stmt_check = $db->prepare($sql_check);
    $params_check = array_merge([$id_user], $ids);
    $stmt_check->execute($params_check);
    $filled_cnt = (int)$stmt_check->fetchColumn();

    // Если заполненных ответов меньше, чем всего вопросов, тест не полностью пройден
    if ($filled_cnt < count($ids)) {
        echo 'not_full';
        exit;
    }

    // 3. Все ответы есть – обновляем statysTest = 1
    $sql_update = "
        UPDATE scheduledtest
        SET statysTest = 1
        WHERE id_user = ?
          AND id_createtest IN ($placeholders)
    ";

    $stmt_upd = $db->prepare($sql_update);
    $params_upd = array_merge([$id_user], $ids);
    $ok = $stmt_upd->execute($params_upd);

    echo $ok ? 'ok' : 'error';

} catch (Exception $e) {

    echo 'error';
}