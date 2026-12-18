# Harun-Delipoyraz-DGD703-Final-Project

Final Project

\[Holy Guns]



> Drive your tank forward in a straigth road and shoot at obstacles/enemies to reach the end.



Name: \[Harun Delipoyraz] · Student No: \[2504040209] · GitHub: \[DeepH8]  

Unity version: 6000.3.10f1  

Figma board: \[https://www.figma.com/design/8gJv5sDWeYhsTNTJ3u0M3w/Untitled?node-id=0-1\&t=j1Z3wMHdPnWUFcSG-1]  



1\. Concept

Player spawns in a straight road, their vehicle automatically drives forward (no gas/brake). The goal is to reach the end of the road without dying to finish the level. Enemies and obstacles appear on the road and the sides, which the players clear by turning the turret and shooting.



2\. Core Mechanic

\- The player: Turn the turret left and right, shoot

\- Win when: Reach the end

\- Lose when: Vehicle is immobilized



3\. Controls

| Key / Input      | Action     |

|------------------|------------|

| Left/Right Arrows| Turn turret|

| 1 2 3 4          | Fire shells|

| Esc              | Pause



4\. UI Vision

\- What should the UI feel like? Rough and metalic, simple design

\- Which games inspired your UI and what did you take from each? War Thunder-Inspiration for icons, scope

\- How does your UI help the player? What can they understand at a glance? They can understand that they have different shell types they can choose from, slider gives instant clue of turning by sliding action 



5\. Style Guide

Font(s) | Martius |

Colours | #3C4146 (background), #6E747A (buttons), #FFFFFF |

Button style | Boxy shapes, \[45 degrees bezel feel if possible] |

Reference resolution | 1920 × 1080, Match 0.5 |



6\. Project Structure

Assets/

&#x20; Scenes/    Splash, MainMenu, Game

&#x20; Scripts/

&#x20; Art/UI/

&#x20; Fonts/

&#x20; Prefabs/



\- Scenes in Build order: 0 Splash/Loading· 1 MainMenu · 2 Game

\- Naming: PascalCase, no spaces, no Turkish characters (e.g. `UI\_Button\_Play.png`, `PauseMenu.cs`)



7\. Screen List

Update the Status column as you work.



| # | Screen | What's on it | Goes to | Status |

|---|------------------|------------|----------|----------|

| 1 | Splash | Logo, loading bar | Main Menu (auto) | In Unity |

| 2 | Main Menu       | Title, Play, Settings, Quit | Game, Settings | In Unity |

| 3 | Settings        | Volume slider, music toggle, ?quality dropdown?, Back | Main Menu | In Unity |

| 4 | Game HUD        | Slider, Fire buttons, Pause button | Pause, Game Over | Planned |

| 5 | Pause           | Resume,                    | Game,           | Planned |

| 6 | Game Over / Win | Result, Restart, Main Menu | Game, Main Menu | Planned |



Status: Planned / Wireframed / In Unity / Done



8\. Juice List

At least 5 different effects across the project.



| # | Where | Effect | Trigger | DOTween | Status |

|---|----------|---------|-----------|---------------|----------|

| 1 | Main Menu buttons | Punch scale | Click | DOPunchScale | Done |

| 2 | Title | Breathing | Always (loop) | DOScale + Yoyo | Done |

| 3 | Splash bar | Fill, then punch | Scene start | DOFillAmount, DOPunchScale | In Unity |

| 4 | Score text | Pop | Score changes | DOPunchScale | Planned |

| 5 | Game Over panel | Scale in + fade | Game ends | DOScale, DOFade | Planned |



9\. Playtest

(Filled in class on 17 December.)

\- Tester: \[Kate] 

\- What confused them: Quit button did not work, there is no clue for controls whatsoever, no pause menu

\- What they liked: Liked the main menu style and buttons (different color shells)

\- What I changed after the test: Quit button is functional, text cue for controls and pause menu



10\. AI Use

Which AI tools did you use and for what? (e.g. "ChatGPT for a DOTween error", "Midjourney for the background")  

Write "None" if you didn't use any.



11\. Credits \& Licences

Every font, image, icon, sound or asset you didn't make yourself, with its link and licence.

