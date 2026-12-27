# My-Unity-Horror-Game
<p>My first Unity game. It takes heavy inspiration from Roblox: Doors.</p>
<img width="480" height="270" alt="tree room" src="https://github.com/user-attachments/assets/e468931a-a3ca-4140-9a6c-776e0d6a46dd" /><br>
<p>https://dpath02.itch.io/exit-not-found<br>
To play the game just download the zip file, extract it, and run "My Project.exe"</p>
<h2>Controls</h2>
<ul>
	<li>wasd to move</li>
	<li>space to jump</li>
	<li>escape to unlock the mouse and go back to the menu</li>
	<li>M1 to pick-up</li>
	<li>M2 to use</li>
	<li>Q to drop</li>
</ul>
<h2>Development Progress</h2>
<ul>
	<li>Movement</li>
    <li>Room generation</li>
    <li>Enemy <s>sphere</s> mesh!</li>
	<li>Menu</li>
	<li>Items</li>
</ul>
<img width="480" alt="main image" src="https://github.com/user-attachments/assets/13e6880b-6db9-4f0e-a54a-f7dc335aaccd" /><br>
<h2>Bugs</h2>
<ul>
	<li><s>Sprinting into the corner of a room causes you to clip out of the map</s><br>Switched from pure translate to physics</li>
	<li><s>Picking up items in the center room is slightly un-repsonsive</s><br>Raycasts collide with triggers; The enemy also uses raycasts though so I still have the same number of bugs</li>
	<li><s>Scratch that the raycasts and phyiscs are just buggy and inconsistant</s></li>
	<li><s>Enemy raycast blocked by centre room trigger; Hiding spots are planned but I'd like it to be controled</s><br>Added what I'm starting to think won't be the last custom function to get around a lack of a built-in alternative</li>
	<li><s><s>Items</s> Apples despawn after walking through door; Looking into it</s><br>Stopped rooms removing reference on destroy</li>
	<li>Items can be dropped through walls; I know why but don't how to fix it</li>
	<li><s>Enemy Navmesh agent doesn't register as on the navmesh; Currently dissabled</s><br>Turns out "not close enough to the navmesh" means not within the cm. left the default baseOffset values</li>
	<li><s>Several bugs that will never see the light of itch.io and will only be kept record in the Hackclub Terra devlogs</s></li>
	<li>Not exactly a bug but loading the game still has it's flaws such as spawning in an enemy the moment you spawn in and items not being held by the player on spawn? First one can probably be fixed by saving AFTER the next room properly spawns in, not before. Will have to deal with save scum to avoid the enemy though</li>
	<li>Volume bars don't seem to have as much of an effect as they should (can't mute)</li>
	<li><s>Enemy doesn't charge the way it seems to face</s><br>NavMeshAgent.Move does NOT, infact, apply relative movement but global movement</li>
	<li>Player sometimes dies on spawn without the 1s void immunity</li>
</ul>
<h2>Credits</h2>
<ul>
	<li>Campfire Painting: Jerome, Reshan, Yumeth and Dineth (Campfire Brisbane)</li>
</ul>
