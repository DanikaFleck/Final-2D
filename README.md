# GDIM 31 Final: 2D
## Devlogs
### Milestone 1

Among many technical problems, one that I encountered that really stuck out to me was the null exception error. I encountered it at many points during the process of making this project as I am not great at the Unity side of the programming. Within my player game object I ran into the null exception error when trying to reference the rigid body. The solution at first was difficult for me to understand because it seemed like it was an error with the code. Usually in my head compilation errors have to do with the code. But after looking at the prelearning slides I was able to troubleshoot. In the inspector, under the player object, I had to select the rigid body component and make sure that I selected the player rigid body. This got rid of the error, though I did make this same mistake many more times after with other componenets. 

### Milestone 2

I ran into quite a few issues of course, but the one that took me the most time was my checklist UI not showing up, and then subsequently not showing up correctly. The checkbox UI was not appearing, and the fix was simply in the inspector I had to rescale the checklist as it was as extremely small. Once I fixed that, the required items were not being checked off correctly. No matter how many required items I kicked, none of the items would appear as checked off. Initially I had the item kicked gameobject being directly compared to the item gameobjects in the checklist. This did not work properly, so I tried giving the 3 required items the tag "required" and then compared the tags to tags of the gamobjects in the checklist. That only checked off one item no matter how many required items I kicked. The fix I made was to change the tags of each of the required items. Instead of having each required item with the tag "required" I created 3 tags "required1", "required2", and "required3" and assigned them individually to each of the 3 items. Finally it worked! Like this error, most of the errors I encountered were not compilation errors, but run-time errors. My approach to all of these errors was to implement debug logs for each method being called and each value being used. For this issue specifically, the way I was able to see what was wrong was I had a debug log print the tag of the item kicked and the tag of the item in the list. Additionally, I had the each method name print using debug log as soon as the method ran so I could see what method was not running. I figure I should also thank the LAs for all the help at office hours this week and the last! I went to nearly every office hour this week!

## Playtesting Reports
### Milestone 1
#### Report 1

playtest report: i really like the visual design of your level, it looks really cool! it could use some visible barriers, and unfortunately it seems like the UI does not show up. I like the movement and the power of the player's jumps, it works well with the gamespace being oriented up/down. one bug i found was that the player falls through the ground at the end of the game, but it didn't seem to repeat and can be easily fixed for milestone 2.

#### Report 2

I like what you did with the background. Sometimes it felt like the kick was a bit lagged though. I noticed that you tried to match the platforms to the clouds in the background which was a nice touch. The layout was interesting and fun while not being too hard. The controls felt smooth overall. Unfortunately it seems you weren't able to finish the UI, but you still did a good job. 

### Milestone 2
#### Report 1

Works exactly how its intended to! UI looks clean and works as expected. The level is cute and well put together. Mechanics work great. Controls feel responsive. Only thing is the collision of the character onto the platforms. It allows the cats head to poke through before actually colliding. Other than that its great!! again, love the level design!

#### Report 2

All the mechanics work as intended! The game feels responsive and the UI is as it should be. The only criticism i have is that the items ui is cut off a bit on the right side edge. I simple move left or shrinking of the UI would fix. Other than that, amazing job! The level looks great and the music is whimsical.


## In Class Final Devlogs
### W9
- When working on the final today in class, I started creating a tile pallete.
- I was reviewing the notes from Week 6 to create a tile map.
- I am still confused how to make a sprite sheet out of the tile map, but I'll watch a youtube video tonight.

### W10
- Fixed the checkbox UI to actually display
- Required items also disply now
- I was working on making sure that the items that are kicked get marked off under the hood and also within the UI (not done with that yet though)

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)
