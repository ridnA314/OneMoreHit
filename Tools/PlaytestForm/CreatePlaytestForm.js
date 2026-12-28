// One More Hit 플레이테스트 설문을 구글 폼으로 만드는 Apps Script.
// script.google.com의 새 프로젝트에 전체를 붙여 넣고 createPlaytestForm을 실행한다.
// 실행할 때마다 새 폼이 하나씩 생긴다.

// 비워 두면 폼에 표시하지 않는다
const MAKER = '';
const GAME_URL = '';

const SCORES = ['1', '2', '3', '4', '5', '해당 없음'];
const AGREE_GUIDE = '1 = 전혀 아니다, 5 = 매우 그렇다. 겪지 못했으면 해당 없음을 골라 주세요.';
const FUN_GUIDE = '1 = 지루했다, 5 = 매우 재미있었다. 겪지 못했으면 해당 없음을 골라 주세요.';

function createPlaytestForm() {
  const form = FormApp.create('One More Hit 플레이테스트 설문', true);
  form.setDescription(getIntro())
    .setProgressBar(true)
    .setShowLinkToRespondAgain(false)
    .setConfirmationMessage('응답을 보냈습니다. 플레이해 주셔서 고맙습니다!');

  addBasicInfo(form);
  addFirstRun(form);
  addSecondRun(form);
  addUnderstanding(form);
  addGameFeel(form);
  addBalance(form);
  addMotivation(form);
  addIdentity(form);
  addBestAndWorst(form);

  Logger.log('편집 주소: ' + form.getEditUrl());
  Logger.log('응답 주소: ' + form.getPublishedUrl());
}

function getIntro() {
  const lines = [];
  if (MAKER) lines.push('만든 사람: ' + MAKER);
  if (GAME_URL) lines.push('게임 주소: ' + GAME_URL);
  if (lines.length > 0) lines.push('');

  lines.push(
    '새로 만든 계정으로 시작해 2회차가 끝날 때까지 플레이해 주세요. 약 15분 걸립니다.',
    '',
    '1. 이 페이지를 적고 다음으로 넘어간 뒤 게임을 시작합니다.',
    '2. 재미 타임라인은 플레이하면서 적습니다. 게임에서 ESC를 누르면 시간이 멈춥니다.',
    '3. 그다음 페이지는 게임 내용을 담고 있으니 플레이가 끝난 뒤에 넘겨 주세요.',
    '',
    '다 적을 때까지 이 창을 닫지 마세요.'
  );
  return lines.join('\n');
}

function addBasicInfo(form) {
  form.addTextItem().setTitle('플레이한 사람').setRequired(true);
  form.addDateTimeItem().setTitle('플레이 날짜 / 시간').setRequired(true);
  addChoice(form, '사용한 기기', ['마우스', '트랙패드']);
  addChoice(form, '클리커 게임 경험', ['없음', '몇 번 해 봄', '즐겨 함']);
}

function addFirstRun(form) {
  addPage(form, '재미 타임라인: 1회차',
    '플레이하면서 적어 주세요. 구간은 게임 화면 왼쪽 위의 남은 시간으로 나눕니다.\n'
    + '시간은 강화나 도감 화면을 연 동안에도 멈춥니다. 마왕전은 끝난 뒤에 적어 주세요.');
  addTimeline(form, '1회차 재미 점수', [
    '1회차 파밍 초반 (04:00~03:00)',
    '1회차 파밍 중반 (03:00~01:15)',
    '1회차 파밍 후반 (01:15~00:00)',
    '1회차 마왕전',
    '환생 화면'
  ]);
}

function addSecondRun(form) {
  addPage(form, '재미 타임라인: 2회차', '1회차와 같은 방법으로 적어 주세요. 2회차에서 멈춰도 됩니다.');
  addTimeline(form, '2회차 재미 점수', [
    '2회차 파밍 전반 (시작~02:00)',
    '2회차 파밍 후반 (02:00~00:00)',
    '2회차 마왕전',
    '3회차 이후 (했다면)'
  ]);

  addChoice(form, '마지막으로 한 회차', ['1회차', '2회차', '3회차', '4회차 이상']);
  addChoice(form, '마지막 마왕전의 결과', ['이겼다', '졌다', '하지 않았다']);
  addShort(form, '마왕의 남은 체력', '졌다면 게임 오버 화면에 나온 숫자를 적어 주세요.');
}

function addUnderstanding(form) {
  addPage(form, '이해도', '여기부터는 플레이가 끝난 뒤에 적어 주세요.');
  addGrid(form, '이해도', AGREE_GUIDE, [
    '설명 없이도 뭘 해야 할지 바로 알 수 있었다',
    '보따리를 열고 아이템을 팔아 골드를 버는 방법을 바로 알았다',
    '장비 강화가 마왕전에도 도움이 된다는 것을 알았다',
    '환생 화면에서 어떤 스킬을 먼저 배울지 고르기 쉬웠다'
  ]);
  addShort(form, '헷갈리거나 막혔던 부분');
  addShort(form, '강화가 마왕전에 도움이 된다는 것을 알게 된 때', '몰랐다면 비워 두세요.');
  addShort(form, '가장 먼저 배운 스킬');
  addChoice(form, '왼쪽 아래의 마왕 호출 버튼', ['썼다', '알지만 안 썼다', '있는 줄 몰랐다']);
}

function addGameFeel(form) {
  addPage(form, '게임필');
  addGrid(form, '게임필', AGREE_GUIDE, [
    '클릭·구매·업그레이드할 때 반응이 시원했다',
    '마몽을 때리는 손맛이 좋았다',
    '보따리 열기와 아이템 팔기는 여러 번 해도 즐거웠다',
    '마왕을 때리는 손맛이 좋았다'
  ]);
  addShort(form, '반응이나 손맛이 좋았거나 아쉬웠던 이유');
  addShort(form, '보따리 열기와 아이템 팔기가 귀찮아진 때');
}

function addBalance(form) {
  addPage(form, '밸런스');
  addGrid(form, '밸런스', AGREE_GUIDE, [
    '비용과 성장 속도가 적당했다',
    '첫 강화를 사기까지 걸린 시간이 적당했다',
    '마왕의 공격을 보고 피할 수 있었다',
    '환생한 뒤 지난 회차보다 빨리 강해졌다'
  ]);
  addChoice(form, '1회차의 파밍 시간 (4분)', ['짧았다', '적당했다', '길었다']);
  addChoice(form, '마왕의 난이도', ['쉬웠다', '적당했다', '어려웠다']);
  addShort(form, '성장이 너무 느리거나 빨랐던 구간');
  addShort(form, '피하기 어려웠던 마왕의 공격');
  addShort(form, '환생한 뒤 달라졌다고 느낀 점');
}

function addMotivation(form) {
  addPage(form, '지속 동기');
  addGrid(form, '지속 동기', AGREE_GUIDE, [
    '다음 목표가 보였고 더 하고 싶었다',
    '마왕에게 진 뒤 다시 도전하고 싶었다',
    '다음 환생에서 배우고 싶은 스킬이 있었다',
    '도감을 더 채우고 싶었다'
  ]);
  addShort(form, '끄고 싶었던 시점', '회차와 화면의 남은 시간을 적어 주세요. 없었다면 비워 두세요.');
  addShort(form, '다음 환생에서 배우고 싶은 스킬');
  addShort(form, '더 하고 싶었거나 그만하고 싶었던 이유');
}

function addIdentity(form) {
  addPage(form, '완성도·개성');
  addGrid(form, '완성도·개성', AGREE_GUIDE, [
    '그림·글·UI가 잘 어울리고 이 게임만의 느낌이 있었다',
    '용사가 꼬마를 때리는 설정이 재미있었다',
    '마왕이 올 시간이 가까워질수록 긴장됐다',
    '효과음과 음악이 장면에 어울렸다'
  ]);
  addShort(form, '어색했던 그림, 글, UI, 소리');
  addShort(form, '꼬마를 때리는 설정이 불편했다면 그 이유');
  addShort(form, '마왕이 올 시간이 가까워질 때 알아챈 변화');
}

function addBestAndWorst(form) {
  const moments = ['1회차 파밍', '1회차 마왕전', '환생 화면', '2회차 파밍', '2회차 마왕전', '3회차 이후'];

  addPage(form, '제일 좋았던 순간', '하나만 골라 적어 주세요.');
  addChoice(form, '좋았던 순간은 언제였나요?', moments);
  addLong(form, '좋았던 순간', '무슨 일이 있었는지 적어 주세요.');
  addLong(form, '좋았던 이유');

  addPage(form, '제일 거슬린 순간', '하나만 골라 적어 주세요.');
  addChoice(form, '거슬린 순간은 언제였나요?', moments);
  addLong(form, '사실', '무슨 일이 있었나요?');
  addLong(form, '영향', '그래서 어떻게 느꼈나요?');
  addLong(form, '제안', '어떻게 바꾸면 좋을까요?');
  const bugQuestion = form.addMultipleChoiceItem()
    .setTitle('버그나 이상한 동작이 있었나요?')
    .setHelpText('멈춤, 잘못된 숫자, 눌리지 않는 버튼, 나지 않는 소리처럼 고장으로 보인 것')
    .setRequired(true);

  const bugPage = addPage(form, '버그와 이상한 동작', '가장 심했던 것 하나를 먼저 적어 주세요.');
  addShort(form, '버그가 일어난 때', '회차와 화면의 남은 시간');
  addShort(form, '하고 있던 행동');
  addLong(form, '일어난 일');
  addChoice(form, '다시 해도 일어나나요?', ['예', '아니오', '안 해 봄']);
  addLong(form, '다른 버그', '더 있다면 때, 행동, 일어난 일을 한 줄에 하나씩 적어 주세요.', false);

  // 버그가 없으면 버그 페이지를 건너뛰고 제출한다
  bugQuestion.setChoices([
    bugQuestion.createChoice('없었다', FormApp.PageNavigationType.SUBMIT),
    bugQuestion.createChoice('있었다', bugPage)
  ]);
}

function addTimeline(form, title, sections) {
  addGrid(form, title, FUN_GUIDE, sections);
  sections.forEach(section =>
    addShort(form, section, '무슨 일이 있었나 / 왜 그렇게 느꼈나'));
}

function addPage(form, title, guide) {
  const page = form.addPageBreakItem().setTitle(title);
  if (guide) page.setHelpText(guide);
  return page;
}

function addGrid(form, title, guide, rows) {
  form.addGridItem().setTitle(title).setHelpText(guide).setRows(rows).setColumns(SCORES).setRequired(true);
}

function addChoice(form, title, values) {
  form.addMultipleChoiceItem().setTitle(title).setChoiceValues(values).setRequired(true);
}

function addShort(form, title, guide) {
  const item = form.addTextItem().setTitle(title);
  if (guide) item.setHelpText(guide);
}

function addLong(form, title, guide, isRequired = true) {
  const item = form.addParagraphTextItem().setTitle(title).setRequired(isRequired);
  if (guide) item.setHelpText(guide);
}
