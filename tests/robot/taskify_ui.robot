*** Settings ***
Library           SeleniumLibrary
Library           DateTime
Suite Setup       Open Taskify Browser
Suite Teardown    Close All Browsers

*** Variables ***
${BASE_URL}       http://localhost:5100
${BROWSER}        headlesschrome
${PROJECT_NAME}   Robot Test Project

*** Keywords ***
Open Taskify Browser
    ${ts}=    Get Current Date    result_format=epoch
    Set Suite Variable    ${PROJECT_NAME}    Robot Test Project ${ts}
    Open Browser    ${BASE_URL}    ${BROWSER}
    Set Selenium Timeout    10s
    Wait Until Page Contains    Taskify Kanban Platform

*** Test Cases ***
User Can Switch Profiles And See Sample Projects
    [Documentation]    Verifies US1: 5 predefined users and 3 sample projects load without login.
    Wait Until Page Contains    Taskify Platform
    Wait Until Page Contains    Mobile Companion
    Wait Until Page Contains    Observability & SRE
    ${options}=    Get List Items    xpath=//select
    Length Should Be    ${options}    5

User Can Create A New Project
    [Documentation]    Verifies US2/FR-003: creating a new project adds it to the list.
    Input Text    xpath=//input[@placeholder="Project name"]    ${PROJECT_NAME}
    Input Text    xpath=//input[@placeholder="Description (optional)"]    Created by Selenium Robot
    Click Button    xpath=//button[normalize-space()="Create"]
    Wait Until Page Contains    ${PROJECT_NAME}

User Can Create And Move Tasks With Role Enforcement
    [Documentation]    Verifies US2/FR-005: task creation, forward move, Engineer backward block, and PM backward move.
    Click Link    xpath=//a[normalize-space()="${PROJECT_NAME}"]
    Wait Until Page Contains    Kanban Board
    Wait Until Element Is Visible    xpath=//div[@data-testid="column-ToDo"]
    Wait Until Element Is Visible    xpath=//div[@data-testid="column-Done"]

    # Switch to Engineer
    Go To    ${BASE_URL}
    Wait Until Page Contains    Taskify Kanban Platform
    Select From List By Label    xpath=//select    Bob (Eng) (Engineer)
    Click Link    xpath=//a[normalize-space()="${PROJECT_NAME}"]
    Wait Until Page Contains    Kanban Board (Bob (Eng))

    # Create task in ToDo
    Input Text    xpath=//input[@placeholder="New task title"]    Robot Kanban Task
    Click Button    xpath=//button[normalize-space()="Add Task"]
    Wait Until Element Contains    xpath=//div[@data-testid="column-ToDo"]    Robot Kanban Task

    # Move forward ToDo -> InProgress as Engineer (allowed)
    ${move_select}=    Set Variable    xpath=//div[@data-testid="column-ToDo"]//div[@data-testid="task-card"][.//strong[text()="Robot Kanban Task"]]//select[@data-testid="move-select"]
    Select From List By Value    ${move_select}    InProgress
    Wait Until Element Contains    xpath=//div[@data-testid="column-InProgress"]    Robot Kanban Task

    # Attempt backward move InProgress -> ToDo as Engineer (blocked)
    ${move_back}=    Set Variable    xpath=//div[@data-testid="column-InProgress"]//div[@data-testid="task-card"][.//strong[text()="Robot Kanban Task"]]//select[@data-testid="move-select"]
    Select From List By Value    ${move_back}    ToDo
    Wait Until Page Contains Element    xpath=//p[@style="color: red;"]

    # Switch to Product Manager and move backward (allowed)
    Go To    ${BASE_URL}
    Wait Until Page Contains    Taskify Kanban Platform
    Select From List By Label    xpath=//select    Alice (PM) (ProductManager)
    Click Link    xpath=//a[normalize-space()="${PROJECT_NAME}"]
    Wait Until Page Contains    Kanban Board (Alice (PM))
    ${pm_move_back}=    Set Variable    xpath=//div[@data-testid="column-InProgress"]//div[@data-testid="task-card"][.//strong[text()="Robot Kanban Task"]]//select[@data-testid="move-select"]
    Select From List By Value    ${pm_move_back}    ToDo
    Wait Until Element Contains    xpath=//div[@data-testid="column-ToDo"]    Robot Kanban Task

User Can Reassign Task With Role Enforcement
    [Documentation]    Verifies FR-004: PM can assign task, another Engineer cannot reassign it.
    ${assignee_select}=    Set Variable    xpath=//div[@data-testid="column-ToDo"]//div[@data-testid="task-card"][.//strong[text()="Robot Kanban Task"]]//select[@data-testid="assignee-select"]
    Select From List By Label    ${assignee_select}    Bob (Eng)

    # Switch to Charlie (Eng) and verify reassign is rejected
    Go To    ${BASE_URL}
    Wait Until Page Contains    Taskify Kanban Platform
    Select From List By Label    xpath=//select    Charlie (Eng) (Engineer)
    Click Link    xpath=//a[normalize-space()="${PROJECT_NAME}"]
    Wait Until Page Contains    Kanban Board (Charlie (Eng))
    ${charlie_select}=    Set Variable    xpath=//div[@data-testid="column-ToDo"]//div[@data-testid="task-card"][.//strong[text()="Robot Kanban Task"]]//select[@data-testid="assignee-select"]
    Select From List By Label    ${charlie_select}    Diana (Eng)
    Wait Until Page Contains Element    xpath=//p[@style="color: red;"]

User Can Add Comment On Task
    [Documentation]    Verifies US3/FR-006: expanding comments and posting displays comment on the task card.
    ${summary}=    Set Variable    xpath=//div[@data-testid="column-ToDo"]//div[@data-testid="task-card"][.//strong[text()="Robot Kanban Task"]]//details/summary
    Click Element    ${summary}
    ${comment_input}=    Set Variable    xpath=//div[@data-testid="column-ToDo"]//div[@data-testid="task-card"][.//strong[text()="Robot Kanban Task"]]//input[@placeholder="Add comment..."]
    Wait Until Element Is Visible    ${comment_input}
    Input Text    ${comment_input}    Verified via Robot Selenium
    ${post_btn}=    Set Variable    xpath=//div[@data-testid="column-ToDo"]//div[@data-testid="task-card"][.//strong[text()="Robot Kanban Task"]]//button[normalize-space()="Post"]
    Click Button    ${post_btn}
    Wait Until Page Contains    Verified via Robot Selenium
