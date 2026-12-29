using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;
using System.Reflection;
using System.IO;
using UnityEngine.SceneManagement;
using System.Reflection;
using System.Collections;
using System.Threading.Tasks;
using System.Linq;
using System.Collections.Specialized;

namespace Mod
{
    public class AbilityMenu : MonoBehaviour
    {
        public GameObject Gui;
        public GameObject Abilityimagemanager;
        public Text desctext;

        public void Start()
        {
     
            if (FindObjectOfType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
                es.AddComponent<StandaloneInputModule>();
            }

            var canvas = FindObjectOfType<Canvas>().gameObject;
            canvas.AddComponent<GraphicRaycaster>();
            canvas.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

            var backgroundObject = new GameObject("GuiBackground");
            var image = backgroundObject.AddComponent<Image>();
            image.sprite = Mod.MenuBackground;
            image.transform.SetParent(canvas.transform);
            image.rectTransform.sizeDelta = new Vector2(1000, 750);
            image.rectTransform.anchoredPosition = Vector3.zero;
            image.color = new Color(1f, 1f, 1f, 1f);

            var XbuttonObject = new GameObject("XButton");
            var image2 = XbuttonObject.AddComponent<Image>();
            image2.sprite = Mod.GuiX;
            image2.transform.SetParent(image.transform);
            image2.rectTransform.sizeDelta = new Vector2(175, 75);
            image2.rectTransform.anchoredPosition = new Vector2(385, 285);
            image2.color = new Color(1f, 1f, 1f, 1f);

            var button = XbuttonObject.AddComponent<Button>();
            button.targetGraphic = image2;
            button.onClick.AddListener(() => image.gameObject.SetActive(false));

            var faceObject = new GameObject("FacePhoto");
            var image3 = faceObject.AddComponent<Image>();
            image3.sprite = gameObject.GetComponent<SpriteRenderer>().sprite;
            image3.transform.SetParent(image.transform);
            image3.rectTransform.sizeDelta = new Vector2(295, 295);
            image3.rectTransform.anchoredPosition = new Vector2(-270, -35);
            image3.color = new Color(1f, 1f, 1f, 1f);

            var Limbimagemanager = new GameObject("LimbManager");

            var Limbimagemanager1 = Limbimagemanager.AddComponent<Image>();
            Limbimagemanager1.sprite = Mod.BlankSheet;
            Limbimagemanager1.transform.SetParent(image.transform);
            Limbimagemanager1.rectTransform.sizeDelta = new Vector2(100, 100);
            Limbimagemanager1.rectTransform.anchoredPosition = new Vector2(-25, 180);
            Limbimagemanager1.color = new Color(1f, 1f, 1f, 0f);

            var gridLayout = Limbimagemanager.AddComponent<GridLayoutGroup>();
            gridLayout.cellSize = new Vector2(85f, 50f);
            gridLayout.spacing = new Vector2(20f, 10f);
            gridLayout.startCorner = GridLayoutGroup.Corner.UpperLeft;
            gridLayout.startAxis = GridLayoutGroup.Axis.Vertical;
            gridLayout.childAlignment = TextAnchor.UpperLeft;
            gridLayout.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout.constraintCount = 5;

            var LimbObject1 = new GameObject("Limb1");
            var limbimage1 = LimbObject1.AddComponent<Image>();
            limbimage1.sprite = Mod.BlankSheet;
            limbimage1.transform.SetParent(Limbimagemanager.transform);
            limbimage1.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton = LimbObject1.AddComponent<Button>();
            limbbutton.targetGraphic = limbimage1;
            limbbutton.onClick.AddListener(HeadListen);

            limbbutton.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(LimbObject1.transform);
            var text = textObject.AddComponent<Text>();
            text.rectTransform.sizeDelta = Vector2.zero;
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = Vector2.one;
            text.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text.text = "Head";
            text.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text.fontSize = 15;
            text.color = Color.black;
            text.alignment = TextAnchor.MiddleCenter;

            var LimbObject2 = new GameObject("Limb2");
            var limbimage2 = LimbObject2.AddComponent<Image>();
            limbimage2.sprite = Mod.BlankSheet;
            limbimage2.transform.SetParent(Limbimagemanager.transform);
            limbimage2.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton2 = LimbObject2.AddComponent<Button>();
            limbbutton2.targetGraphic = limbimage2;
            limbbutton2.onClick.AddListener(UpperListen);

            limbbutton2.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject2 = new GameObject("Text");
            textObject2.transform.SetParent(LimbObject2.transform);
            var text2 = textObject2.AddComponent<Text>();
            text2.rectTransform.sizeDelta = Vector2.zero;
            text2.rectTransform.anchorMin = Vector2.zero;
            text2.rectTransform.anchorMax = Vector2.one;
            text2.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text2.text = "Upper Body";
            text2.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text2.fontSize = 15;
            text2.color = Color.black;
            text2.alignment = TextAnchor.MiddleCenter;

            var LimbObject3 = new GameObject("Limb3");
            var limbimage3 = LimbObject3.AddComponent<Image>();
            limbimage3.sprite = Mod.BlankSheet;
            limbimage3.transform.SetParent(Limbimagemanager.transform);
            limbimage3.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton3 = LimbObject3.AddComponent<Button>();
            limbbutton3.targetGraphic = limbimage3;
            limbbutton3.onClick.AddListener(MiddleListen);

            limbbutton3.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject3 = new GameObject("Text");
            textObject3.transform.SetParent(LimbObject3.transform);
            var text3 = textObject3.AddComponent<Text>();
            text3.rectTransform.sizeDelta = Vector2.zero;
            text3.rectTransform.anchorMin = Vector2.zero;
            text3.rectTransform.anchorMax = Vector2.one;
            text3.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text3.text = "Middle Body";
            text3.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text3.fontSize = 15;
            text3.color = Color.black;
            text3.alignment = TextAnchor.MiddleCenter;

            var LimbObject4 = new GameObject("Limb4");
            var limbimage4 = LimbObject4.AddComponent<Image>();
            limbimage4.sprite = Mod.BlankSheet;
            limbimage4.transform.SetParent(Limbimagemanager.transform);
            limbimage4.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton4 = LimbObject4.AddComponent<Button>();
            limbbutton4.targetGraphic = limbimage4;
            limbbutton4.onClick.AddListener(LowerListen);

            limbbutton4.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject4 = new GameObject("Text");
            textObject4.transform.SetParent(LimbObject4.transform);
            var text4 = textObject4.AddComponent<Text>();
            text4.rectTransform.sizeDelta = Vector2.zero;
            text4.rectTransform.anchorMin = Vector2.zero;
            text4.rectTransform.anchorMax = Vector2.one;
            text4.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text4.text = "Lower Body";
            text4.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text4.fontSize = 15;
            text4.color = Color.black;
            text4.alignment = TextAnchor.MiddleCenter;

            var LimbObject5 = new GameObject("Limb5");
            var limbimage5 = LimbObject5.AddComponent<Image>();
            limbimage5.sprite = Mod.BlankSheet;
            limbimage5.transform.SetParent(Limbimagemanager.transform);
            limbimage5.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton5 = LimbObject5.AddComponent<Button>();
            limbbutton5.targetGraphic = limbimage5;
            limbbutton5.onClick.AddListener(UpperLegFrontListen);

            limbbutton5.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject5 = new GameObject("Text");
            textObject5.transform.SetParent(LimbObject5.transform);
            var text5 = textObject5.AddComponent<Text>();
            text5.rectTransform.sizeDelta = Vector2.zero;
            text5.rectTransform.anchorMin = Vector2.zero;
            text5.rectTransform.anchorMax = Vector2.one;
            text5.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text5.text = "Upper Leg Front";
            text5.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text5.fontSize = 15;
            text5.color = Color.black;
            text5.alignment = TextAnchor.MiddleCenter;

            var LimbObject6 = new GameObject("Limb6");
            var limbimage6 = LimbObject6.AddComponent<Image>();
            limbimage6.sprite = Mod.BlankSheet;
            limbimage6.transform.SetParent(Limbimagemanager.transform);
            limbimage6.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton6 = LimbObject6.AddComponent<Button>();
            limbbutton6.targetGraphic = limbimage6;
            limbbutton6.onClick.AddListener(LowerLegFrontListen);

            limbbutton6.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject6 = new GameObject("Text");
            textObject6.transform.SetParent(LimbObject6.transform);
            var text6 = textObject6.AddComponent<Text>();
            text6.rectTransform.sizeDelta = Vector2.zero;
            text6.rectTransform.anchorMin = Vector2.zero;
            text6.rectTransform.anchorMax = Vector2.one;
            text6.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text6.text = "Lower Leg Front";
            text6.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text6.fontSize = 15;
            text6.color = Color.black;
            text6.alignment = TextAnchor.MiddleCenter;

            var LimbObject7 = new GameObject("Limb7");
            var limbimage7 = LimbObject7.AddComponent<Image>();
            limbimage7.sprite = Mod.BlankSheet;
            limbimage7.transform.SetParent(Limbimagemanager.transform);
            limbimage7.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton7 = LimbObject7.AddComponent<Button>();
            limbbutton7.targetGraphic = limbimage7;
            limbbutton7.onClick.AddListener(FrontFootListen);

            limbbutton7.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject7 = new GameObject("Text");
            textObject7.transform.SetParent(LimbObject7.transform);
            var text7 = textObject7.AddComponent<Text>();
            text7.rectTransform.sizeDelta = Vector2.zero;
            text7.rectTransform.anchorMin = Vector2.zero;
            text7.rectTransform.anchorMax = Vector2.one;
            text7.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text7.text = "Front Foot";
            text7.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text7.fontSize = 15;
            text7.color = Color.black;
            text7.alignment = TextAnchor.MiddleCenter;

            var LimbObject8 = new GameObject("Limb8");
            var limbimage8 = LimbObject8.AddComponent<Image>();
            limbimage8.sprite = Mod.BlankSheet;
            limbimage8.transform.SetParent(Limbimagemanager.transform);
            limbimage8.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton8 = LimbObject8.AddComponent<Button>();
            limbbutton8.targetGraphic = limbimage8;
            limbbutton8.onClick.AddListener(UpperLegListen);

            limbbutton8.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject8 = new GameObject("Text");
            textObject8.transform.SetParent(LimbObject8.transform);
            var text8 = textObject8.AddComponent<Text>();
            text8.rectTransform.sizeDelta = Vector2.zero;
            text8.rectTransform.anchorMin = Vector2.zero;
            text8.rectTransform.anchorMax = Vector2.one;
            text8.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text8.text = "Upper Leg";
            text8.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text8.fontSize = 15;
            text8.color = Color.black;
            text8.alignment = TextAnchor.MiddleCenter;

            var LimbObject9 = new GameObject("Limb9");
            var limbimage9 = LimbObject9.AddComponent<Image>();
            limbimage9.sprite = Mod.BlankSheet;
            limbimage9.transform.SetParent(Limbimagemanager.transform);
            limbimage9.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton9 = LimbObject9.AddComponent<Button>();
            limbbutton9.targetGraphic = limbimage9;
            limbbutton9.onClick.AddListener(LowerLegListen);

            limbbutton9.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject9 = new GameObject("Text");
            textObject9.transform.SetParent(LimbObject9.transform);
            var text9 = textObject9.AddComponent<Text>();
            text9.rectTransform.sizeDelta = Vector2.zero;
            text9.rectTransform.anchorMin = Vector2.zero;
            text9.rectTransform.anchorMax = Vector2.one;
            text9.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text9.text = "Lower Leg";
            text9.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text9.fontSize = 15;
            text9.color = Color.black;
            text9.alignment = TextAnchor.MiddleCenter;

            var LimbObject10 = new GameObject("Limb10");
            var limbimage10 = LimbObject10.AddComponent<Image>();
            limbimage10.sprite = Mod.BlankSheet;
            limbimage10.transform.SetParent(Limbimagemanager.transform);
            limbimage10.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton10 = LimbObject10.AddComponent<Button>();
            limbbutton10.targetGraphic = limbimage10;
            limbbutton10.onClick.AddListener(FootListen);

            limbbutton10.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject10 = new GameObject("Text");
            textObject10.transform.SetParent(LimbObject10.transform);
            var text10 = textObject10.AddComponent<Text>();
            text10.rectTransform.sizeDelta = Vector2.zero;
            text10.rectTransform.anchorMin = Vector2.zero;
            text10.rectTransform.anchorMax = Vector2.one;
            text10.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text10.text = "Foot";
            text10.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text10.fontSize = 15;
            text10.color = Color.black;
            text10.alignment = TextAnchor.MiddleCenter;

            var LimbObject11 = new GameObject("Limb11");
            var limbimage11 = LimbObject11.AddComponent<Image>();
            limbimage11.sprite = Mod.BlankSheet;
            limbimage11.transform.SetParent(Limbimagemanager.transform);
            limbimage11.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton11 = LimbObject11.AddComponent<Button>();
            limbbutton11.targetGraphic = limbimage11;
            limbbutton11.onClick.AddListener(UpperArmFrontListen);

            limbbutton11.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject11 = new GameObject("Text");
            textObject11.transform.SetParent(LimbObject11.transform);
            var text11 = textObject11.AddComponent<Text>();
            text11.rectTransform.sizeDelta = Vector2.zero;
            text11.rectTransform.anchorMin = Vector2.zero;
            text11.rectTransform.anchorMax = Vector2.one;
            text11.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text11.text = "Upper Arm Front";
            text11.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text11.fontSize = 15;
            text11.color = Color.black;
            text11.alignment = TextAnchor.MiddleCenter;

            var LimbObject12 = new GameObject("Limb12");
            var limbimage12 = LimbObject12.AddComponent<Image>();
            limbimage12.sprite = Mod.BlankSheet;
            limbimage12.transform.SetParent(Limbimagemanager.transform);
            limbimage12.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton12 = LimbObject12.AddComponent<Button>();
            limbbutton12.targetGraphic = limbimage12;
            limbbutton12.onClick.AddListener(LowerArmFrontListen);

            limbbutton12.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject12 = new GameObject("Text");
            textObject12.transform.SetParent(LimbObject12.transform);
            var text12 = textObject12.AddComponent<Text>();
            text12.rectTransform.sizeDelta = Vector2.zero;
            text12.rectTransform.anchorMin = Vector2.zero;
            text12.rectTransform.anchorMax = Vector2.one;
            text12.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text12.text = "Lower Arm Front";
            text12.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text12.fontSize = 15;
            text12.color = Color.black;
            text12.alignment = TextAnchor.MiddleCenter;

            var LimbObject13 = new GameObject("Limb13");
            var limbimage13 = LimbObject13.AddComponent<Image>();
            limbimage13.sprite = Mod.BlankSheet;
            limbimage13.transform.SetParent(Limbimagemanager.transform);
            limbimage13.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton13 = LimbObject13.AddComponent<Button>();
            limbbutton13.targetGraphic = limbimage13;
            limbbutton13.onClick.AddListener(UpperArmListen);

            limbbutton13.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject13 = new GameObject("Text");
            textObject13.transform.SetParent(LimbObject13.transform);
            var text13 = textObject13.AddComponent<Text>();
            text13.rectTransform.sizeDelta = Vector2.zero;
            text13.rectTransform.anchorMin = Vector2.zero;
            text13.rectTransform.anchorMax = Vector2.one;
            text13.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text13.text = "Upper Arm";
            text13.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text13.fontSize = 15;
            text13.color = Color.black;
            text13.alignment = TextAnchor.MiddleCenter;

            var LimbObject14 = new GameObject("Limb14");
            var limbimage14 = LimbObject14.AddComponent<Image>();
            limbimage14.sprite = Mod.BlankSheet;
            limbimage14.transform.SetParent(Limbimagemanager.transform);
            var limbbutton14 = LimbObject14.AddComponent<Button>();
            limbbutton14.targetGraphic = limbimage14;
            limbbutton14.onClick.AddListener(LowerArmListen);

            limbbutton14.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject14 = new GameObject("Text");
            textObject14.transform.SetParent(LimbObject14.transform);
            var text14 = textObject14.AddComponent<Text>();
            text14.rectTransform.sizeDelta = Vector2.zero;
            text14.rectTransform.anchorMin = Vector2.zero;
            text14.rectTransform.anchorMax = Vector2.one;
            text14.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text14.text = "Lower Arm";
            text14.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text14.fontSize = 15;
            text14.color = Color.black;
            text14.alignment = TextAnchor.MiddleCenter;

            var LimbObject15 = new GameObject("AllLimbs");
            var limbimage15 = LimbObject15.AddComponent<Image>();
            limbimage15.sprite = Mod.BlankSheet;
            limbimage15.transform.SetParent(Limbimagemanager.transform);
            limbimage15.color = new Color(1f, 1f, 1f, 1f);
            var limbbutton15 = LimbObject15.AddComponent<Button>();
            limbbutton15.targetGraphic = limbimage15;
            limbbutton15.onClick.AddListener(FullBodyListen);

            limbbutton15.colors = new ColorBlock
            {
                colorMultiplier = 1f,
                normalColor = new Color(1f, 1f, 1f, 1f),
                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
            };

            var textObject15 = new GameObject("Text");
            textObject15.transform.SetParent(LimbObject15.transform);
            var text15 = textObject15.AddComponent<Text>();
            text15.rectTransform.sizeDelta = Vector2.zero;
            text15.rectTransform.anchorMin = Vector2.zero;
            text15.rectTransform.anchorMax = Vector2.one;
            text15.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            text15.text = "Full Body";
            text15.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            text15.fontSize = 15;
            text15.color = Color.black;
            text15.alignment = TextAnchor.MiddleCenter;

            var AbilityBackgroundObject1 = new GameObject("AbilityBackground1");
            var AbilityBackgroundimage1 = AbilityBackgroundObject1.AddComponent<Image>();
            AbilityBackgroundimage1.sprite = Mod.LongBlankSheet;
            AbilityBackgroundimage1.transform.SetParent(image.transform);
            AbilityBackgroundimage1.rectTransform.sizeDelta = new Vector2(520, 250);
            AbilityBackgroundimage1.rectTransform.anchoredPosition = new Vector2(180, -80);
            AbilityBackgroundimage1.color = new Color(1f, 1f, 1f, 1f);

            Abilityimagemanager = new GameObject("AbilityManager");
            var Abilityimagemanager1 = Abilityimagemanager.AddComponent<Image>();
            Abilityimagemanager1.sprite = Mod.BlankSheet;
            Abilityimagemanager1.transform.SetParent(image.transform);
            Abilityimagemanager1.rectTransform.sizeDelta = new Vector2(100, 100);
            Abilityimagemanager1.rectTransform.anchoredPosition = new Vector2(-25, -10);
            Abilityimagemanager1.color = new Color(1f, 1f, 1f, 0f);

            var gridLayout2 = Abilityimagemanager.AddComponent<GridLayoutGroup>();
            gridLayout2.cellSize = new Vector2(70f, 70f);
            gridLayout2.spacing = new Vector2(40f, 00f);
            gridLayout2.startCorner = GridLayoutGroup.Corner.UpperLeft;
            gridLayout2.startAxis = GridLayoutGroup.Axis.Vertical;
            gridLayout2.childAlignment = TextAnchor.UpperLeft;
            gridLayout2.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            gridLayout2.constraintCount = 5;

            var DescObject1 = new GameObject("Desc1");
            var Descimage1 = DescObject1.AddComponent<Image>();
            Descimage1.sprite = Mod.LongBlankSheet;
            Descimage1.transform.SetParent(image.transform);
            Descimage1.rectTransform.sizeDelta = new Vector2(520, 70);
            Descimage1.rectTransform.anchoredPosition = new Vector2(180, -245);
            Descimage1.color = new Color(1f, 1f, 1f, 1f);
            var desctextObject = new GameObject("desctext");
            desctextObject.transform.SetParent(DescObject1.transform);
            desctext = desctextObject.AddComponent<Text>();
            desctext.rectTransform.sizeDelta = Vector2.zero;
            desctext.rectTransform.anchorMin = Vector2.zero;
            desctext.rectTransform.anchorMax = Vector2.one;
            desctext.rectTransform.anchoredPosition = new Vector2(0f, 0f);
            desctext.text = "";
            desctext.font = Resources.FindObjectsOfTypeAll<Font>()[0];
            desctext.fontSize = 25;
            desctext.color = Color.black;
            desctext.alignment = TextAnchor.MiddleCenter;


            image.gameObject.SetActive(false);

            gameObject.GetComponent<PhysicalBehaviour>().ContextMenuOptions.Buttons.Add(new ContextMenuButton("Ability Menu", "Choose The Abilities", "Choose The Abilities", new UnityAction[1]
            {
                (UnityAction) (() =>
                {
                    image.gameObject.SetActive(true);
                })
            }));
        }

        private void HeadListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Ken)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.KenbunshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(KenbunshokuHakiGui);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui0);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<HakiType>().Hao)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HaoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HaoshokuHakiGui);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui0);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui0);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui0);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui0);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui0);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui0);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui0);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui0);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui0);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void UpperListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui1);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui1);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui1);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui1);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui1);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui1);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui1);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gomu")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.Gear2Icon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(Gear2Gui);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void MiddleListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui2);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui2);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui2);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui2);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui2);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui2);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui2);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void LowerListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui3);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui3);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui3);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui3);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui3);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui3);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui3);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui3);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui3);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui3);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void UpperLegFrontListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui4);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui4);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui4);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui4);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui4);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui4);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui4);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui4);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui4);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui4);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void LowerLegFrontListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui5);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.IceTimeCapsule;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(IceTimeCapsuleGui2);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui5);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui5);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui5);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui5);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui5);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui5);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui5);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui5);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui5);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<BlackLeg>())
                {
                    var Ability1 = new GameObject("Ability1");
                    var image1 = Ability1.AddComponent<Image>();
                    image1.sprite = Mod.CollierShootIcon;
                    image1.transform.SetParent(Abilityimagemanager.transform);
                    image1.color = new Color(1f, 1f, 1f, 1f);

                    var button = Ability1.AddComponent<Button>();
                    button.targetGraphic = image1;
                    button.onClick.AddListener(CollierShootGui1);

                    button.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability2 = new GameObject("Ability2");
                    var image2 = Ability2.AddComponent<Image>();
                    image2.sprite = Mod.MoutonShotIcon;
                    image2.transform.SetParent(Abilityimagemanager.transform);
                    image2.color = new Color(1f, 1f, 1f, 1f);

                    var button2 = Ability2.AddComponent<Button>();
                    button2.targetGraphic = image2;
                    button2.onClick.AddListener(MoutonShotGui1);

                    button2.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability3 = new GameObject("Ability3");
                    var image3 = Ability3.AddComponent<Image>();
                    image3.sprite = Mod.FlanchetShootIcon;
                    image3.transform.SetParent(Abilityimagemanager.transform);
                    image3.color = new Color(1f, 1f, 1f, 1f);

                    var button3 = Ability3.AddComponent<Button>();
                    button3.targetGraphic = image3;
                    button3.onClick.AddListener(FlanchetShootGui1);

                    button3.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability4 = new GameObject("Ability4");
                    var image4 = Ability4.AddComponent<Image>();
                    image4.sprite = Mod.JoueShootIcon;
                    image4.transform.SetParent(Abilityimagemanager.transform);
                    image4.color = new Color(1f, 1f, 1f, 1f);

                    var button4 = Ability4.AddComponent<Button>();
                    button4.targetGraphic = image4;
                    button4.onClick.AddListener(JoueShootGui1);

                    button4.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability5 = new GameObject("Ability5");
                    var image5 = Ability5.AddComponent<Image>();
                    image5.sprite = Mod.VeauShotIcon;
                    image5.transform.SetParent(Abilityimagemanager.transform);
                    image5.color = new Color(1f, 1f, 1f, 1f);

                    var button5 = Ability5.AddComponent<Button>();
                    button5.targetGraphic = image5;
                    button5.onClick.AddListener(VeauShotGui1);

                    button5.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability6 = new GameObject("Ability6");
                    var image6 = Ability6.AddComponent<Image>();
                    image6.sprite = Mod.ConcasseIcon;
                    image6.transform.SetParent(Abilityimagemanager.transform);
                    image6.color = new Color(1f, 1f, 1f, 1f);

                    var button6 = Ability6.AddComponent<Button>();
                    button6.targetGraphic = image6;
                    button6.onClick.AddListener(ConcasseGui1);

                    button6.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability7 = new GameObject("Ability7");
                    var image7 = Ability7.AddComponent<Image>();
                    image7.sprite = Mod.ExtraHachiIcon;
                    image7.transform.SetParent(Abilityimagemanager.transform);
                    image7.color = new Color(1f, 1f, 1f, 1f);

                    var button7 = Ability7.AddComponent<Button>();
                    button7.targetGraphic = image7;
                    button7.onClick.AddListener(ExtraHachiGui1);

                    button7.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };
                }
            }
        }

        private void FrontFootListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui6);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui6);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui6);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui6);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability0 = new GameObject("Ability0");
                        var image0 = Ability0.AddComponent<Image>();
                        image0.sprite = Mod.SparkStepIcon;
                        image0.transform.SetParent(Abilityimagemanager.transform);
                        image0.color = new Color(1f, 1f, 1f, 1f);

                        var button0 = Ability0.AddComponent<Button>();
                        button0.targetGraphic = image0;
                        button0.onClick.AddListener(SparkStepGui1);

                        button0.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui6);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui6);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui6);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui6);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui6);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui6);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gomu")
                    {
                        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OPModTransformations_Gomu_Gear2>())
                        {
                            var Ability1 = new GameObject("Ability1");
                            var image1 = Ability1.AddComponent<Image>();
                            image1.sprite = Mod.GomuGomuNoJetStampIcon;
                            image1.transform.SetParent(Abilityimagemanager.transform);
                            image1.color = new Color(1f, 1f, 1f, 1f);

                            var button = Ability1.AddComponent<Button>();
                            button.targetGraphic = image1;
                            button.onClick.AddListener(GomuGomuNoJetStampGui1);

                            button.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }

                        else
                        {
                            var Ability1 = new GameObject("Ability1");
                            var image1 = Ability1.AddComponent<Image>();
                            image1.sprite = Mod.GomuGomuNoStampIcon;
                            image1.transform.SetParent(Abilityimagemanager.transform);
                            image1.color = new Color(1f, 1f, 1f, 1f);

                            var button = Ability1.AddComponent<Button>();
                            button.targetGraphic = image1;
                            button.onClick.AddListener(GomuGomuNoStampGui1);

                            button.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gura")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.SeaquakeIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(SeaquakeGui3);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void UpperLegListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui7);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui7);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui7);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui7);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui7);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui7);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui7);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui7);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui7);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui7);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void LowerLegListen()
        {

            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui8);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.IceTimeCapsule;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(IceTimeCapsuleGui1);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui8);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui8);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui8);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui8);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui8);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui8);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui8);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui8);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui8);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<BlackLeg>())
                {
                    var Ability1 = new GameObject("Ability1");
                    var image1 = Ability1.AddComponent<Image>();
                    image1.sprite = Mod.CollierShootIcon;
                    image1.transform.SetParent(Abilityimagemanager.transform);
                    image1.color = new Color(1f, 1f, 1f, 1f);

                    var button = Ability1.AddComponent<Button>();
                    button.targetGraphic = image1;
                    button.onClick.AddListener(CollierShootGui2);

                    button.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability2 = new GameObject("Ability2");
                    var image2 = Ability2.AddComponent<Image>();
                    image2.sprite = Mod.MoutonShotIcon;
                    image2.transform.SetParent(Abilityimagemanager.transform);
                    image2.color = new Color(1f, 1f, 1f, 1f);

                    var button2 = Ability2.AddComponent<Button>();
                    button2.targetGraphic = image2;
                    button2.onClick.AddListener(MoutonShotGui2);

                    button2.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability3 = new GameObject("Ability3");
                    var image3 = Ability3.AddComponent<Image>();
                    image3.sprite = Mod.FlanchetShootIcon;
                    image3.transform.SetParent(Abilityimagemanager.transform);
                    image3.color = new Color(1f, 1f, 1f, 1f);

                    var button3 = Ability3.AddComponent<Button>();
                    button3.targetGraphic = image3;
                    button3.onClick.AddListener(FlanchetShootGui2);

                    button3.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability4 = new GameObject("Ability4");
                    var image4 = Ability4.AddComponent<Image>();
                    image4.sprite = Mod.JoueShootIcon;
                    image4.transform.SetParent(Abilityimagemanager.transform);
                    image4.color = new Color(1f, 1f, 1f, 1f);

                    var button4 = Ability4.AddComponent<Button>();
                    button4.targetGraphic = image4;
                    button4.onClick.AddListener(JoueShootGui2);

                    button4.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability5 = new GameObject("Ability5");
                    var image5 = Ability5.AddComponent<Image>();
                    image5.sprite = Mod.VeauShotIcon;
                    image5.transform.SetParent(Abilityimagemanager.transform);
                    image5.color = new Color(1f, 1f, 1f, 1f);

                    var button5 = Ability5.AddComponent<Button>();
                    button5.targetGraphic = image5;
                    button5.onClick.AddListener(VeauShotGui2);

                    button5.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability6 = new GameObject("Ability6");
                    var image6 = Ability6.AddComponent<Image>();
                    image6.sprite = Mod.ConcasseIcon;
                    image6.transform.SetParent(Abilityimagemanager.transform);
                    image6.color = new Color(1f, 1f, 1f, 1f);

                    var button6 = Ability6.AddComponent<Button>();
                    button6.targetGraphic = image6;
                    button6.onClick.AddListener(ConcasseGui2);

                    button6.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };

                    var Ability7 = new GameObject("Ability7");
                    var image7 = Ability7.AddComponent<Image>();
                    image7.sprite = Mod.ExtraHachiIcon;
                    image7.transform.SetParent(Abilityimagemanager.transform);
                    image7.color = new Color(1f, 1f, 1f, 1f);

                    var button7 = Ability7.AddComponent<Button>();
                    button7.targetGraphic = image7;
                    button7.onClick.AddListener(ExtraHachiGui2);

                    button7.colors = new ColorBlock
                    {
                        colorMultiplier = 1f,
                        normalColor = new Color(1f, 1f, 1f, 1f),
                        highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                        pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                        disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                    };
                }
            }
        }

        private void FootListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui9);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui9);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui9);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui9);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability0 = new GameObject("Ability0");
                        var image0 = Ability0.AddComponent<Image>();
                        image0.sprite = Mod.SparkStepIcon;
                        image0.transform.SetParent(Abilityimagemanager.transform);
                        image0.color = new Color(1f, 1f, 1f, 1f);

                        var button0 = Ability0.AddComponent<Button>();
                        button0.targetGraphic = image0;
                        button0.onClick.AddListener(SparkStepGui2);

                        button0.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui9);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui9);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui9);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui9);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui9);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui9);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gomu")
                    {
                        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OPModTransformations_Gomu_Gear2>())
                        {
                            var Ability1 = new GameObject("Ability1");
                            var image1 = Ability1.AddComponent<Image>();
                            image1.sprite = Mod.GomuGomuNoJetStampIcon;
                            image1.transform.SetParent(Abilityimagemanager.transform);
                            image1.color = new Color(1f, 1f, 1f, 1f);

                            var button = Ability1.AddComponent<Button>();
                            button.targetGraphic = image1;
                            button.onClick.AddListener(GomuGomuNoJetStampGui2);

                            button.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }

                        else
                        {
                            var Ability1 = new GameObject("Ability1");
                            var image1 = Ability1.AddComponent<Image>();
                            image1.sprite = Mod.GomuGomuNoStampIcon;
                            image1.transform.SetParent(Abilityimagemanager.transform);
                            image1.color = new Color(1f, 1f, 1f, 1f);

                            var button = Ability1.AddComponent<Button>();
                            button.targetGraphic = image1;
                            button.onClick.AddListener(GomuGomuNoStampGui2);

                            button.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gura")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.SeaquakeIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(SeaquakeGui4);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void UpperArmFrontListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui10);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui10);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui10);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui10);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui10);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui10);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui10);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui10);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui10);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui10);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void LowerArmFrontListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui11);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.IceAgeIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(IceAgeGui1);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.IceSaberIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(IceSaberGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.IceTimeIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(IceTimeGui1);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.IceBlockPartisanIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(IceBlockPartisanGui1);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability5 = new GameObject("Ability5");
                        var image5 = Ability5.AddComponent<Image>();
                        image5.sprite = Mod.IceBlockPheasantIcon;
                        image5.transform.SetParent(Abilityimagemanager.transform);
                        image5.color = new Color(1f, 1f, 1f, 1f);

                        var button5 = Ability5.AddComponent<Button>();
                        button5.targetGraphic = image5;
                        button5.onClick.AddListener(IceBlockPheasantGui1);

                        button5.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability6 = new GameObject("Ability6");
                        var image6 = Ability6.AddComponent<Image>();
                        image6.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image6.transform.SetParent(Abilityimagemanager.transform);
                        image6.color = new Color(1f, 1f, 1f, 1f);

                        var button6 = Ability6.AddComponent<Button>();
                        button6.targetGraphic = image6;
                        button6.onClick.AddListener(HieLogiaInvulnerabilityGui11);

                        button6.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability7 = new GameObject("Ability7");
                        var image7 = Ability7.AddComponent<Image>();
                        image7.sprite = Mod.HieLogiaTransformationIcon;
                        image7.transform.SetParent(Abilityimagemanager.transform);
                        image7.color = new Color(1f, 1f, 1f, 1f);

                        var button7 = Ability7.AddComponent<Button>();
                        button7.targetGraphic = image7;
                        button7.onClick.AddListener(HieLogiaTransformationGui11);

                        button7.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability8 = new GameObject("Ability8");
                        var image8 = Ability8.AddComponent<Image>();
                        image8.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image8.transform.SetParent(Abilityimagemanager.transform);
                        image8.color = new Color(1f, 1f, 1f, 1f);

                        var button8 = Ability8.AddComponent<Button>();
                        button8.targetGraphic = image8;
                        button8.onClick.AddListener(NoHieLogiaInvulnerabilityGui11);

                        button8.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.ElThorSmiteIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(ElThorSmiteGui1);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.ElThorBeamIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(ElThorBeamGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.SangoIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(SangoGui1);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.VariIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(VariGui1);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability5 = new GameObject("Ability5");
                        var image5 = Ability5.AddComponent<Image>();
                        image5.sprite = Mod.RaigoIcon;
                        image5.transform.SetParent(Abilityimagemanager.transform);
                        image5.color = new Color(1f, 1f, 1f, 1f);

                        var button5 = Ability5.AddComponent<Button>();
                        button5.targetGraphic = image5;
                        button5.onClick.AddListener(RaigoGui1);

                        button5.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability6 = new GameObject("Ability6");
                        var image6 = Ability6.AddComponent<Image>();
                        image6.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image6.transform.SetParent(Abilityimagemanager.transform);
                        image6.color = new Color(1f, 1f, 1f, 1f);

                        var button6 = Ability6.AddComponent<Button>();
                        button6.targetGraphic = image6;
                        button6.onClick.AddListener(GoroLogiaInvulnerabilityGui11);

                        button6.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability7 = new GameObject("Ability7");
                        var image7 = Ability7.AddComponent<Image>();
                        image7.sprite = Mod.GoroLogiaTransformationIcon;
                        image7.transform.SetParent(Abilityimagemanager.transform);
                        image7.color = new Color(1f, 1f, 1f, 1f);

                        var button7 = Ability7.AddComponent<Button>();
                        button7.targetGraphic = image7;
                        button7.onClick.AddListener(GoroLogiaTransformationGui11);

                        button7.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability8 = new GameObject("Ability8");
                        var image8 = Ability8.AddComponent<Image>();
                        image8.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image8.transform.SetParent(Abilityimagemanager.transform);
                        image8.color = new Color(1f, 1f, 1f, 1f);

                        var button8 = Ability8.AddComponent<Button>();
                        button8.targetGraphic = image8;
                        button8.onClick.AddListener(NoGoroLogiaInvulnerabilityGui11);

                        button8.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.WhiteOutIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(WhiteOutGui1);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.WhiteBlowIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(WhiteBlowGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.WhiteStrikeIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(WhiteStrikeGui1);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.WhiteSnakeIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(WhiteSnakeGui1);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability6 = new GameObject("Ability6");
                        var image6 = Ability6.AddComponent<Image>();
                        image6.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image6.transform.SetParent(Abilityimagemanager.transform);
                        image6.color = new Color(1f, 1f, 1f, 1f);

                        var button6 = Ability6.AddComponent<Button>();
                        button6.targetGraphic = image6;
                        button6.onClick.AddListener(MokuLogiaInvulnerabilityGui11);

                        button6.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability7 = new GameObject("Ability7");
                        var image7 = Ability7.AddComponent<Image>();
                        image7.sprite = Mod.MokuLogiaTransformationIcon;
                        image7.transform.SetParent(Abilityimagemanager.transform);
                        image7.color = new Color(1f, 1f, 1f, 1f);

                        var button7 = Ability7.AddComponent<Button>();
                        button7.targetGraphic = image7;
                        button7.onClick.AddListener(MokuLogiaTransformationGui11);

                        button7.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability8 = new GameObject("Ability8");
                        var image8 = Ability8.AddComponent<Image>();
                        image8.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image8.transform.SetParent(Abilityimagemanager.transform);
                        image8.color = new Color(1f, 1f, 1f, 1f);

                        var button8 = Ability8.AddComponent<Button>();
                        button8.targetGraphic = image8;
                        button8.onClick.AddListener(NoMokuLogiaInvulnerabilityGui11);

                        button8.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gomu")
                    {
                        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OPModTransformations_Gomu_Gear2>())
                        {
                            var Ability1 = new GameObject("Ability1");
                            var image1 = Ability1.AddComponent<Image>();
                            image1.sprite = Mod.GomuGomuNoJetPistolIcon;
                            image1.transform.SetParent(Abilityimagemanager.transform);
                            image1.color = new Color(1f, 1f, 1f, 1f);

                            var button = Ability1.AddComponent<Button>();
                            button.targetGraphic = image1;
                            button.onClick.AddListener(GomuGomuNoJetPistolGui1);

                            button.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability2 = new GameObject("Ability2");
                            var image2 = Ability2.AddComponent<Image>();
                            image2.sprite = Mod.GomuGomuNoJetBazookaIcon;
                            image2.transform.SetParent(Abilityimagemanager.transform);
                            image2.color = new Color(1f, 1f, 1f, 1f);

                            var button2 = Ability2.AddComponent<Button>();
                            button2.targetGraphic = image2;
                            button2.onClick.AddListener(GomuGomuNoJetBazookaGui1);

                            button2.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability3 = new GameObject("Ability3");
                            var image3 = Ability3.AddComponent<Image>();
                            image3.sprite = Mod.GomuGomuNoJetRocketIcon;
                            image3.transform.SetParent(Abilityimagemanager.transform);
                            image3.color = new Color(1f, 1f, 1f, 1f);

                            var button3 = Ability3.AddComponent<Button>();
                            button3.targetGraphic = image3;
                            button3.onClick.AddListener(GomuGomuNoJetRocketGui1);

                            button3.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability4 = new GameObject("Ability4");
                            var image4 = Ability4.AddComponent<Image>();
                            image4.sprite = Mod.GomuGomuNoJetGatlingIcon;
                            image4.transform.SetParent(Abilityimagemanager.transform);
                            image4.color = new Color(1f, 1f, 1f, 1f);

                            var button4 = Ability4.AddComponent<Button>();
                            button4.targetGraphic = image4;
                            button4.onClick.AddListener(GomuGomuNoJetGatlingGui1);

                            button4.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability5 = new GameObject("Ability5");
                            var image5 = Ability5.AddComponent<Image>();
                            image5.sprite = Mod.GomuGomuNoJetBulletIcon;
                            image5.transform.SetParent(Abilityimagemanager.transform);
                            image5.color = new Color(1f, 1f, 1f, 1f);

                            var button5 = Ability5.AddComponent<Button>();
                            button5.targetGraphic = image5;
                            button5.onClick.AddListener(GomuGomuNoJetBulletGui1);

                            button5.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }

                        else
                        {
                            var Ability1 = new GameObject("Ability1");
                            var image1 = Ability1.AddComponent<Image>();
                            image1.sprite = Mod.GomuGomuNoPistolIcon;
                            image1.transform.SetParent(Abilityimagemanager.transform);
                            image1.color = new Color(1f, 1f, 1f, 1f);

                            var button = Ability1.AddComponent<Button>();
                            button.targetGraphic = image1;
                            button.onClick.AddListener(GomuGomuNoPistolGui1);

                            button.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability2 = new GameObject("Ability2");
                            var image2 = Ability2.AddComponent<Image>();
                            image2.sprite = Mod.GomuGomuNoBazookaIcon;
                            image2.transform.SetParent(Abilityimagemanager.transform);
                            image2.color = new Color(1f, 1f, 1f, 1f);

                            var button2 = Ability2.AddComponent<Button>();
                            button2.targetGraphic = image2;
                            button2.onClick.AddListener(GomuGomuNoBazookaGui1);

                            button2.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability3 = new GameObject("Ability3");
                            var image3 = Ability3.AddComponent<Image>();
                            image3.sprite = Mod.GomuGomuNoRocketIcon;
                            image3.transform.SetParent(Abilityimagemanager.transform);
                            image3.color = new Color(1f, 1f, 1f, 1f);

                            var button3 = Ability3.AddComponent<Button>();
                            button3.targetGraphic = image3;
                            button3.onClick.AddListener(GomuGomuNoRocketGui1);

                            button3.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability4 = new GameObject("Ability4");
                            var image4 = Ability4.AddComponent<Image>();
                            image4.sprite = Mod.GomuGomuNoGatlingIcon;
                            image4.transform.SetParent(Abilityimagemanager.transform);
                            image4.color = new Color(1f, 1f, 1f, 1f);

                            var button4 = Ability4.AddComponent<Button>();
                            button4.targetGraphic = image4;
                            button4.onClick.AddListener(GomuGomuNoGatlingGui1);

                            button4.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability5 = new GameObject("Ability5");
                            var image5 = Ability5.AddComponent<Image>();
                            image5.sprite = Mod.GomuGomuNoBulletIcon;
                            image5.transform.SetParent(Abilityimagemanager.transform);
                            image5.color = new Color(1f, 1f, 1f, 1f);

                            var button5 = Ability5.AddComponent<Button>();
                            button5.targetGraphic = image5;
                            button5.onClick.AddListener(GomuGomuNoBulletGui1);

                            button5.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gura")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.SeaquakeIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(SeaquakeGui1);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.SeaquakeSphereIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(SeaquakeSphereGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.IslandShakerIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(IslandShakerGui1);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.SeaquakeTsunamiIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(SeaquakeTsunamiGui1);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Ope")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.RoomIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(RoomGui1);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.ShamblesIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(ShamblesGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.TaktIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(TaktGui1);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.MesIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(MesGui1);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability5 = new GameObject("Ability5");
                        var image5 = Ability5.AddComponent<Image>();
                        image5.sprite = Mod.CounterShockIcon;
                        image5.transform.SetParent(Abilityimagemanager.transform);
                        image5.color = new Color(1f, 1f, 1f, 1f);

                        var button5 = Ability5.AddComponent<Button>();
                        button5.targetGraphic = image5;
                        button5.onClick.AddListener(CounterShockGui1);

                        button5.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability6 = new GameObject("Ability6");
                        var image6 = Ability6.AddComponent<Image>();
                        image6.sprite = Mod.ShinzoMassageIcon;
                        image6.transform.SetParent(Abilityimagemanager.transform);
                        image6.color = new Color(1f, 1f, 1f, 1f);

                        var button6 = Ability6.AddComponent<Button>();
                        button6.targetGraphic = image6;
                        button6.onClick.AddListener(ShinzoMassageGui1);

                        button6.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability7 = new GameObject("Ability7");
                        var image7 = Ability7.AddComponent<Image>();
                        image7.sprite = Mod.InjectionShotIcon;
                        image7.transform.SetParent(Abilityimagemanager.transform);
                        image7.color = new Color(1f, 1f, 1f, 1f);

                        var button7 = Ability7.AddComponent<Button>();
                        button7.targetGraphic = image7;
                        button7.onClick.AddListener(InjectionShotGui1);

                        button7.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability8 = new GameObject("Ability8");
                        var image8 = Ability8.AddComponent<Image>();
                        image8.sprite = Mod.GammaKnifeIcon;
                        image8.transform.SetParent(Abilityimagemanager.transform);
                        image8.color = new Color(1f, 1f, 1f, 1f);

                        var button8 = Ability8.AddComponent<Button>();
                        button8.targetGraphic = image8;
                        button8.onClick.AddListener(GammaKnifeGui1);

                        button8.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (other.GetComponent<OneSwordStyle>())
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.ShishiSonsonIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(ShishiSonsonGui1);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Abilityy");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.ThirtySixCaliberPhoenixIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(ThirtySixCaliberPhoenixGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (other.GetComponent<TwoSwordStyle>())
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.ShishiSonsonIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(RhinoCycleGui1);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Abilityy");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.RhinoCycleIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(RhinoCycleGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void UpperArmListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui12);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGui12);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGui12);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGui12);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGui12);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGui12);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGui12);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGui12);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGui12);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGui12);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void LowerArmListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiGui13);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.IceAgeIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(IceAgeGui2);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };


                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.IceSaberIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(IceSaberGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.IceTimeIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(IceTimeGui2);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.IceBlockPartisanIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(IceBlockPartisanGui2);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability5 = new GameObject("Ability5");
                        var image5 = Ability5.AddComponent<Image>();
                        image5.sprite = Mod.IceBlockPheasantIcon;
                        image5.transform.SetParent(Abilityimagemanager.transform);
                        image5.color = new Color(1f, 1f, 1f, 1f);

                        var button5 = Ability5.AddComponent<Button>();
                        button5.targetGraphic = image5;
                        button5.onClick.AddListener(IceBlockPheasantGui2);

                        button5.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability6 = new GameObject("Ability6");
                        var image6 = Ability6.AddComponent<Image>();
                        image6.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image6.transform.SetParent(Abilityimagemanager.transform);
                        image6.color = new Color(1f, 1f, 1f, 1f);

                        var button6 = Ability6.AddComponent<Button>();
                        button6.targetGraphic = image6;
                        button6.onClick.AddListener(HieLogiaInvulnerabilityGui13);

                        button6.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability7 = new GameObject("Ability7");
                        var image7 = Ability7.AddComponent<Image>();
                        image7.sprite = Mod.HieLogiaTransformationIcon;
                        image7.transform.SetParent(Abilityimagemanager.transform);
                        image7.color = new Color(1f, 1f, 1f, 1f);

                        var button7 = Ability7.AddComponent<Button>();
                        button7.targetGraphic = image7;
                        button7.onClick.AddListener(HieLogiaTransformationGui13);

                        button7.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability8 = new GameObject("Ability8");
                        var image8 = Ability8.AddComponent<Image>();
                        image8.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image8.transform.SetParent(Abilityimagemanager.transform);
                        image8.color = new Color(1f, 1f, 1f, 1f);

                        var button8 = Ability8.AddComponent<Button>();
                        button8.targetGraphic = image8;
                        button8.onClick.AddListener(NoHieLogiaInvulnerabilityGui13);

                        button8.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.ElThorSmiteIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(ElThorSmiteGui2);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.ElThorBeamIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(ElThorBeamGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.SangoIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(SangoGui2);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.VariIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(VariGui2);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability5 = new GameObject("Ability5");
                        var image5 = Ability5.AddComponent<Image>();
                        image5.sprite = Mod.RaigoIcon;
                        image5.transform.SetParent(Abilityimagemanager.transform);
                        image5.color = new Color(1f, 1f, 1f, 1f);

                        var button5 = Ability5.AddComponent<Button>();
                        button5.targetGraphic = image5;
                        button5.onClick.AddListener(RaigoGui2);

                        button5.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability6 = new GameObject("Ability6");
                        var image6 = Ability6.AddComponent<Image>();
                        image6.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image6.transform.SetParent(Abilityimagemanager.transform);
                        image6.color = new Color(1f, 1f, 1f, 1f);

                        var button6 = Ability6.AddComponent<Button>();
                        button6.targetGraphic = image6;
                        button6.onClick.AddListener(GoroLogiaInvulnerabilityGui13);

                        button6.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability7 = new GameObject("Ability7");
                        var image7 = Ability7.AddComponent<Image>();
                        image7.sprite = Mod.GoroLogiaTransformationIcon;
                        image7.transform.SetParent(Abilityimagemanager.transform);
                        image7.color = new Color(1f, 1f, 1f, 1f);

                        var button7 = Ability7.AddComponent<Button>();
                        button7.targetGraphic = image7;
                        button7.onClick.AddListener(GoroLogiaTransformationGui13);

                        button7.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability8 = new GameObject("Ability8");
                        var image8 = Ability8.AddComponent<Image>();
                        image8.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image8.transform.SetParent(Abilityimagemanager.transform);
                        image8.color = new Color(1f, 1f, 1f, 1f);

                        var button8 = Ability8.AddComponent<Button>();
                        button8.targetGraphic = image8;
                        button8.onClick.AddListener(NoGoroLogiaInvulnerabilityGui13);

                        button8.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.WhiteOutIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(WhiteOutGui2);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.WhiteBlowIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(WhiteBlowGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.WhiteStrikeIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(WhiteStrikeGui2);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.WhiteSnakeIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(WhiteSnakeGui2);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability6 = new GameObject("Ability6");
                        var image6 = Ability6.AddComponent<Image>();
                        image6.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image6.transform.SetParent(Abilityimagemanager.transform);
                        image6.color = new Color(1f, 1f, 1f, 1f);

                        var button6 = Ability6.AddComponent<Button>();
                        button6.targetGraphic = image6;
                        button6.onClick.AddListener(MokuLogiaInvulnerabilityGui13);

                        button6.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability7 = new GameObject("Ability7");
                        var image7 = Ability7.AddComponent<Image>();
                        image7.sprite = Mod.MokuLogiaTransformationIcon;
                        image7.transform.SetParent(Abilityimagemanager.transform);
                        image7.color = new Color(1f, 1f, 1f, 1f);

                        var button7 = Ability7.AddComponent<Button>();
                        button7.targetGraphic = image7;
                        button7.onClick.AddListener(MokuLogiaTransformationGui13);

                        button7.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability8 = new GameObject("Ability8");
                        var image8 = Ability8.AddComponent<Image>();
                        image8.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image8.transform.SetParent(Abilityimagemanager.transform);
                        image8.color = new Color(1f, 1f, 1f, 1f);

                        var button8 = Ability8.AddComponent<Button>();
                        button8.targetGraphic = image8;
                        button8.onClick.AddListener(NoMokuLogiaInvulnerabilityGui13);

                        button8.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gomu")
                    {
                        if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject.GetComponent<OPModTransformations_Gomu_Gear2>())
                        {
                            var Ability1 = new GameObject("Ability1");
                            var image1 = Ability1.AddComponent<Image>();
                            image1.sprite = Mod.GomuGomuNoJetPistolIcon;
                            image1.transform.SetParent(Abilityimagemanager.transform);
                            image1.color = new Color(1f, 1f, 1f, 1f);

                            var button = Ability1.AddComponent<Button>();
                            button.targetGraphic = image1;
                            button.onClick.AddListener(GomuGomuNoJetPistolGui2);

                            button.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability2 = new GameObject("Ability2");
                            var image2 = Ability2.AddComponent<Image>();
                            image2.sprite = Mod.GomuGomuNoJetBazookaIcon;
                            image2.transform.SetParent(Abilityimagemanager.transform);
                            image2.color = new Color(1f, 1f, 1f, 1f);

                            var button2 = Ability2.AddComponent<Button>();
                            button2.targetGraphic = image2;
                            button2.onClick.AddListener(GomuGomuNoJetBazookaGui2);

                            button2.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability3 = new GameObject("Ability3");
                            var image3 = Ability3.AddComponent<Image>();
                            image3.sprite = Mod.GomuGomuNoJetRocketIcon;
                            image3.transform.SetParent(Abilityimagemanager.transform);
                            image3.color = new Color(1f, 1f, 1f, 1f);

                            var button3 = Ability3.AddComponent<Button>();
                            button3.targetGraphic = image3;
                            button3.onClick.AddListener(GomuGomuNoJetRocketGui2);

                            button3.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability4 = new GameObject("Ability4");
                            var image4 = Ability4.AddComponent<Image>();
                            image4.sprite = Mod.GomuGomuNoJetGatlingIcon;
                            image4.transform.SetParent(Abilityimagemanager.transform);
                            image4.color = new Color(1f, 1f, 1f, 1f);

                            var button4 = Ability4.AddComponent<Button>();
                            button4.targetGraphic = image4;
                            button4.onClick.AddListener(GomuGomuNoJetGatlingGui2);

                            button4.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability5 = new GameObject("Ability5");
                            var image5 = Ability5.AddComponent<Image>();
                            image5.sprite = Mod.GomuGomuNoJetBulletIcon;
                            image5.transform.SetParent(Abilityimagemanager.transform);
                            image5.color = new Color(1f, 1f, 1f, 1f);

                            var button5 = Ability5.AddComponent<Button>();
                            button5.targetGraphic = image5;
                            button5.onClick.AddListener(GomuGomuNoJetBulletGui2);

                            button5.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }

                        else
                        {
                            var Ability1 = new GameObject("Ability1");
                            var image1 = Ability1.AddComponent<Image>();
                            image1.sprite = Mod.GomuGomuNoPistolIcon;
                            image1.transform.SetParent(Abilityimagemanager.transform);
                            image1.color = new Color(1f, 1f, 1f, 1f);

                            var button = Ability1.AddComponent<Button>();
                            button.targetGraphic = image1;
                            button.onClick.AddListener(GomuGomuNoPistolGui2);

                            button.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability2 = new GameObject("Ability2");
                            var image2 = Ability2.AddComponent<Image>();
                            image2.sprite = Mod.GomuGomuNoBazookaIcon;
                            image2.transform.SetParent(Abilityimagemanager.transform);
                            image2.color = new Color(1f, 1f, 1f, 1f);

                            var button2 = Ability2.AddComponent<Button>();
                            button2.targetGraphic = image2;
                            button2.onClick.AddListener(GomuGomuNoBazookaGui2);

                            button2.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability3 = new GameObject("Ability3");
                            var image3 = Ability3.AddComponent<Image>();
                            image3.sprite = Mod.GomuGomuNoRocketIcon;
                            image3.transform.SetParent(Abilityimagemanager.transform);
                            image3.color = new Color(1f, 1f, 1f, 1f);

                            var button3 = Ability3.AddComponent<Button>();
                            button3.targetGraphic = image3;
                            button3.onClick.AddListener(GomuGomuNoRocketGui2);

                            button3.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability4 = new GameObject("Ability4");
                            var image4 = Ability4.AddComponent<Image>();
                            image4.sprite = Mod.GomuGomuNoGatlingIcon;
                            image4.transform.SetParent(Abilityimagemanager.transform);
                            image4.color = new Color(1f, 1f, 1f, 1f);

                            var button4 = Ability4.AddComponent<Button>();
                            button4.targetGraphic = image4;
                            button4.onClick.AddListener(GomuGomuNoGatlingGui2);

                            button4.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };

                            var Ability5 = new GameObject("Ability5");
                            var image5 = Ability5.AddComponent<Image>();
                            image5.sprite = Mod.GomuGomuNoBulletIcon;
                            image5.transform.SetParent(Abilityimagemanager.transform);
                            image5.color = new Color(1f, 1f, 1f, 1f);

                            var button5 = Ability5.AddComponent<Button>();
                            button5.targetGraphic = image5;
                            button5.onClick.AddListener(GomuGomuNoBulletGui2);

                            button5.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Gura")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.SeaquakeIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(SeaquakeGui2);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.SeaquakeSphereIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(SeaquakeSphereGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.IslandShakerIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(IslandShakerGui2);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.SeaquakeTsunamiIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(SeaquakeTsunamiGui2);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        if (transform.root.name.Contains("Whitebeard"))
                        {
                            var Ability5 = new GameObject("Ability5");
                            var image5 = Ability5.AddComponent<Image>();
                            image5.sprite = Mod.HypocenterAttackIcon;
                            image5.transform.SetParent(Abilityimagemanager.transform);
                            image5.color = new Color(1f, 1f, 1f, 1f);

                            var button5 = Ability5.AddComponent<Button>();
                            button5.targetGraphic = image5;
                            button5.onClick.AddListener(HypocenterAttackGui);

                            button5.colors = new ColorBlock
                            {
                                colorMultiplier = 1f,
                                normalColor = new Color(1f, 1f, 1f, 1f),
                                highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                                pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                                disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                            };
                        }
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Ope")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.RoomIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(RoomGui2);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.ShamblesIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(ShamblesGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.TaktIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(TaktGui2);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability4 = new GameObject("Ability4");
                        var image4 = Ability4.AddComponent<Image>();
                        image4.sprite = Mod.MesIcon;
                        image4.transform.SetParent(Abilityimagemanager.transform);
                        image4.color = new Color(1f, 1f, 1f, 1f);

                        var button4 = Ability4.AddComponent<Button>();
                        button4.targetGraphic = image4;
                        button4.onClick.AddListener(MesGui2);

                        button4.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability5 = new GameObject("Ability5");
                        var image5 = Ability5.AddComponent<Image>();
                        image5.sprite = Mod.CounterShockIcon;
                        image5.transform.SetParent(Abilityimagemanager.transform);
                        image5.color = new Color(1f, 1f, 1f, 1f);

                        var button5 = Ability5.AddComponent<Button>();
                        button5.targetGraphic = image5;
                        button5.onClick.AddListener(CounterShockGui2);

                        button5.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability6 = new GameObject("Ability6");
                        var image6 = Ability6.AddComponent<Image>();
                        image6.sprite = Mod.ShinzoMassageIcon;
                        image6.transform.SetParent(Abilityimagemanager.transform);
                        image6.color = new Color(1f, 1f, 1f, 1f);

                        var button6 = Ability6.AddComponent<Button>();
                        button6.targetGraphic = image6;
                        button6.onClick.AddListener(ShinzoMassageGui2);

                        button6.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability7 = new GameObject("Ability7");
                        var image7 = Ability7.AddComponent<Image>();
                        image7.sprite = Mod.InjectionShotIcon;
                        image7.transform.SetParent(Abilityimagemanager.transform);
                        image7.color = new Color(1f, 1f, 1f, 1f);

                        var button7 = Ability7.AddComponent<Button>();
                        button7.targetGraphic = image7;
                        button7.onClick.AddListener(InjectionShotGui2);

                        button7.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability8 = new GameObject("Ability8");
                        var image8 = Ability8.AddComponent<Image>();
                        image8.sprite = Mod.GammaKnifeIcon;
                        image8.transform.SetParent(Abilityimagemanager.transform);
                        image8.color = new Color(1f, 1f, 1f, 1f);

                        var button8 = Ability8.AddComponent<Button>();
                        button8.targetGraphic = image8;
                        button8.onClick.AddListener(GammaKnifeGui2);

                        button8.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (other.GetComponent<OneSwordStyle>())
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.ShishiSonsonIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(ShishiSonsonGui2);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Abilityy");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.ThirtySixCaliberPhoenixIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(ThirtySixCaliberPhoenixGui2);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (other.GetComponent<TwoSwordStyle>())
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.ShishiSonsonIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(RhinoCycleGui2);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.RhinoCycleIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(RhinoCycleGui1);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        private void FullBodyListen()
        {
            foreach (Transform child in Abilityimagemanager.GetComponentsInChildren<Transform>())
            {
                if (child.gameObject.name != "AbilityManager")
                {
                    Destroy(child.gameObject);
                }
            }

            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject != null)
            {
                if (transform.root.gameObject.GetComponent<HakiType>())
                {
                    if (transform.root.gameObject.GetComponent<HakiType>().Buso)
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.BusoshokuHakiIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(BusoshokuHakiFullBody);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }

                if (transform.root.gameObject.GetComponent<FruitType>())
                {
                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Hie")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.HieLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(HieLogiaInvulnerabilityGuiFullBody);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.HieLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(HieLogiaTransformationGuiFullBody);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoHieLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoHieLogiaInvulnerabilityGuiFullBody);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Goro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.GoroLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(GoroLogiaInvulnerabilityGuiFullBody);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.GoroLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(GoroLogiaTransformationGuiFullBody);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoGoroLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoGoroLogiaInvulnerabilityGuiFullBody);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Moku")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.MokuLogiaInvulnerabilityIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button1 = Ability1.AddComponent<Button>();
                        button1.targetGraphic = image1;
                        button1.onClick.AddListener(MokuLogiaInvulnerabilityGuiFullBody);

                        button1.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.MokuLogiaTransformationIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(MokuLogiaTransformationGuiFullBody);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability3 = new GameObject("Ability3");
                        var image3 = Ability3.AddComponent<Image>();
                        image3.sprite = Mod.NoMokuLogiaInvulnerabilityIcon;
                        image3.transform.SetParent(Abilityimagemanager.transform);
                        image3.color = new Color(1f, 1f, 1f, 1f);

                        var button3 = Ability3.AddComponent<Button>();
                        button3.targetGraphic = image3;
                        button3.onClick.AddListener(NoMokuLogiaInvulnerabilityGuiFullBody);

                        button3.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }

                    if (transform.root.gameObject.GetComponent<FruitType>().Fruit == "Kiro")
                    {
                        var Ability1 = new GameObject("Ability1");
                        var image1 = Ability1.AddComponent<Image>();
                        image1.sprite = Mod.OneKiloPressIcon;
                        image1.transform.SetParent(Abilityimagemanager.transform);
                        image1.color = new Color(1f, 1f, 1f, 1f);

                        var button = Ability1.AddComponent<Button>();
                        button.targetGraphic = image1;
                        button.onClick.AddListener(OneKiloPressGui);

                        button.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };

                        var Ability2 = new GameObject("Ability2");
                        var image2 = Ability2.AddComponent<Image>();
                        image2.sprite = Mod.TenThousandKiloPressIcon;
                        image2.transform.SetParent(Abilityimagemanager.transform);
                        image2.color = new Color(1f, 1f, 1f, 1f);

                        var button2 = Ability2.AddComponent<Button>();
                        button2.targetGraphic = image2;
                        button2.onClick.AddListener(TenThousandKiloPressGui);

                        button2.colors = new ColorBlock
                        {
                            colorMultiplier = 1f,
                            normalColor = new Color(1f, 1f, 1f, 1f),
                            highlightedColor = new Color(0.9f, 0.9f, 0.9f, 0.9f),
                            pressedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            selectedColor = new Color(0.8f, 0.8f, 0.8f, 0.8f),
                            disabledColor = new Color(0.7f, 0.7f, 0.7f, 0.7f),
                        };
                    }
                }
            }
        }

        #region HieAbilities
        private void IceAgeGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceAge")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceAge>())
                {
                    limb.AddComponent<OPModAbilities_IceAge>();
                    desctext.text = "Ice Age";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceAge>());
                    desctext.text = "";
                }
            }
        }

        private void IceAgeGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceAge")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceAge>())
                {
                    limb.AddComponent<OPModAbilities_IceAge>();
                    desctext.text = "Ice Age";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceAge>());
                    desctext.text = "";
                }
            }
        }

        private void IceSaberGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceSaber")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceSaber>())
                {
                    limb.AddComponent<OPModAbilities_IceSaber>();
                    desctext.text = "Ice Saber";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceSaber>());
                    desctext.text = "";
                }
            }
        }

        private void IceSaberGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceSaber")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceSaber>())
                {
                    limb.AddComponent<OPModAbilities_IceSaber>();
                    desctext.text = "Ice Saber";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceSaber>());
                    desctext.text = "";
                }
            }
        }

        private void IceTimeGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceTime")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceTime>())
                {
                    limb.AddComponent<OPModAbilities_IceTime>();
                    desctext.text = "Ice Time";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceTime>());
                    desctext.text = "";
                }
            }
        }

        private void IceTimeGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceTime")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceTime>())
                {
                    limb.AddComponent<OPModAbilities_IceTime>();
                    desctext.text = "Ice Time";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceTime>());
                    desctext.text = "";
                }
            }
        }

        private void IceBlockPartisanGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Partisan")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Partisan>())
                {
                    limb.AddComponent<OPModAbilities_Partisan>();
                    desctext.text = "Ice Block: Partisan";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Partisan>());
                    desctext.text = "";
                }
            }
        }

        private void IceBlockPartisanGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Partisan")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Partisan>())
                {
                    limb.AddComponent<OPModAbilities_Partisan>();
                    desctext.text = "Ice Block: Partisan";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Partisan>());
                    desctext.text = "";
                }
            }
        }

        private void IceBallGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceBall")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceBall>())
                {
                    limb.AddComponent<OPModAbilities_IceBall>();
                    desctext.text = "Ice Ball";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceBall>());
                    desctext.text = "";
                }
            }
        }

        private void IceBallGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceBall")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceBall>())
                {
                    limb.AddComponent<OPModAbilities_IceBall>();
                    desctext.text = "Ice Ball";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceBall>());
                    desctext.text = "";
                }
            }
        }

        private void IceBlockPheasantGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_PheasantBeak")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_PheasantBeak>())
                {
                    limb.AddComponent<OPModAbilities_PheasantBeak>();
                    desctext.text = "Ice Block: Pheasant Beak";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_PheasantBeak>());
                    desctext.text = "";
                }
            }
        }

        private void IceBlockPheasantGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_PheasantBeak")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_PheasantBeak>())
                {
                    limb.AddComponent<OPModAbilities_PheasantBeak>();
                    desctext.text = "Ice Block: Pheasant Beak";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_PheasantBeak>());
                    desctext.text = "";
                }
            }
        }

        private void IceTimeCapsuleGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceTimeCapsule")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceTimeCapsule>())
                {
                    limb.AddComponent<OPModAbilities_IceTimeCapsule>();
                    desctext.text = "Ice Time Capsule";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceTimeCapsule>());
                    desctext.text = "";
                }
            }
        }

        private void IceTimeCapsuleGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IceTimeCapsule")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IceTimeCapsule>())
                {
                    limb.AddComponent<OPModAbilities_IceTimeCapsule>();
                    desctext.text = "Ice Time Capsule";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IceTimeCapsule>());
                    desctext.text = "";
                }
            }
        }
        #endregion

        #region OneSwordStyleAbilities
        private void ShishiSonsonGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (other.GetComponent<OneSwordStyle>())
                    {
                        foreach (var components in other.gameObject.GetComponents(typeof(Component)))
                        {
                            if (components.ToString() != "OPModAbilities_ShishiSonson")
                            {
                                if (components.ToString().Contains("OPModAbilities_"))
                                {
                                    Destroy(components);
                                }
                            }
                        }

                        if (!other.GetComponent<OPModAbilities_ShishiSonson>())
                        {
                            other.AddComponent<OPModAbilities_ShishiSonson>().User = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
                            desctext.text = "Shishi Sonson";
                        }

                        else
                        {
                            Destroy(other.GetComponent<OPModAbilities_ShishiSonson>());
                            desctext.text = "";
                        }
                    }
                }
            }
        }

        private void ShishiSonsonGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (other.GetComponent<OneSwordStyle>())
                    {
                        foreach (var components in other.gameObject.GetComponents(typeof(Component)))
                        {
                            if (components.ToString() != "OPModAbilities_ShishiSonson")
                            {
                                if (components.ToString().Contains("OPModAbilities_"))
                                {
                                    Destroy(components);
                                }
                            }
                        }

                        if (!other.GetComponent<OPModAbilities_ShishiSonson>())
                        {
                            other.AddComponent<OPModAbilities_ShishiSonson>().User = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;
                            desctext.text = "Shishi Sonson";
                        }

                        else
                        {
                            Destroy(other.GetComponent<OPModAbilities_ShishiSonson>());
                            desctext.text = "";
                        }
                    }
                }
            }
        }

        private void ThirtySixCaliberPhoenixGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (other.GetComponent<OneSwordStyle>())
                    {
                        foreach (var components in other.gameObject.GetComponents(typeof(Component)))
                        {
                            if (components.ToString() != "OPModAbilities_ThirtySixCaliberPhoenix")
                            {
                                if (components.ToString().Contains("OPModAbilities_"))
                                {
                                    Destroy(components);
                                }
                            }
                        }

                        if (!other.GetComponent<OPModAbilities_ThirtySixCaliberPhoenix>())
                        {
                            other.AddComponent<OPModAbilities_ThirtySixCaliberPhoenix>().User = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
                            desctext.text = "Thirty-Six Caliber Phoenix";
                        }

                        else
                        {
                            Destroy(other.GetComponent<OPModAbilities_ThirtySixCaliberPhoenix>());
                            desctext.text = "";
                        }
                    }
                }
            }
        }

        private void ThirtySixCaliberPhoenixGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (other.GetComponent<OneSwordStyle>())
                    {
                        foreach (var components in other.gameObject.GetComponents(typeof(Component)))
                        {
                            if (components.ToString() != "OPModAbilities_ThirtySixCaliberPhoenix")
                            {
                                if (components.ToString().Contains("OPModAbilities_"))
                                {
                                    Destroy(components);
                                }
                            }
                        }

                        if (!other.GetComponent<OPModAbilities_ThirtySixCaliberPhoenix>())
                        {
                            other.AddComponent<OPModAbilities_ThirtySixCaliberPhoenix>().User = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
                            desctext.text = "Thirty-Six Caliber Phoenix";
                        }

                        else
                        {
                            Destroy(other.GetComponent<OPModAbilities_ThirtySixCaliberPhoenix>());
                            desctext.text = "";
                        }
                    }
                }
            }
        }
        #endregion

        #region TwoSwordStyleAbilities
        private void RhinoCycleGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (other.GetComponent<TwoSwordStyle>())
                    {
                        foreach (var components in other.gameObject.GetComponents(typeof(Component)))
                        {
                            if (components.ToString() != "OPModAbilities_RhinoCycle")
                            {
                                if (components.ToString().Contains("OPModAbilities_"))
                                {
                                    Destroy(components);
                                }
                            }
                        }

                        if (!other.GetComponent<OPModAbilities_RhinoCycle>())
                        {
                            other.AddComponent<OPModAbilities_RhinoCycle>().User = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
                            desctext.text = "Rhino Cycle";
                        }

                        else
                        {
                            Destroy(other.GetComponent<OPModAbilities_RhinoCycle>());
                            desctext.text = "";
                        }
                    }
                }
            }
        }

        private void RhinoCycleGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
                {
                    var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                    if (other.GetComponent<TwoSwordStyle>())
                    {
                        foreach (var components in other.gameObject.GetComponents(typeof(Component)))
                        {
                            if (components.ToString() != "OPModAbilities_RhinoCycle")
                            {
                                if (components.ToString().Contains("OPModAbilities_"))
                                {
                                    Destroy(components);
                                }
                            }
                        }

                        if (!other.GetComponent<OPModAbilities_RhinoCycle>())
                        {
                            other.AddComponent<OPModAbilities_RhinoCycle>().User = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;
                            desctext.text = "Rhino Cycle";
                        }

                        else
                        {
                            Destroy(other.GetComponent<OPModAbilities_RhinoCycle>());
                            desctext.text = "";
                        }
                    }
                }
            }
        }
        #endregion

        #region GoroAbilities
        private void SparkStepGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_SparkStep")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_SparkStep>())
                {
                    limb.AddComponent<OPModAbilities_SparkStep>();
                    desctext.text = "Spark Step";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_SparkStep>());
                    desctext.text = "";
                }
            }
        }

        private void SparkStepGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_SparkStep")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_SparkStep>())
                {
                    limb.AddComponent<OPModAbilities_SparkStep>();
                    desctext.text = "Spark Step";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_SparkStep>());
                    desctext.text = "";
                }
            }
        }

        private void ElThorSmiteGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_ElThorSmite")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_ElThorSmite>())
                {
                    limb.AddComponent<OPModAbilities_ElThorSmite>();
                    desctext.text = "El Thor: Smite";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_ElThorSmite>());
                    desctext.text = "";
                }
            }
        }

        private void ElThorSmiteGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_ElThorSmite")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_ElThorSmite>())
                {
                    limb.AddComponent<OPModAbilities_ElThorSmite>();
                    desctext.text = "El Thor: Smite";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_ElThorSmite>());
                    desctext.text = "";
                }
            }
        }

        private void ElThorBeamGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_ElThorBeam")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_ElThorBeam>())
                {
                    limb.AddComponent<OPModAbilities_ElThorBeam>();
                    desctext.text = "El Thor: Beam";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_ElThorBeam>());
                    desctext.text = "";
                }
            }
        }

        private void ElThorBeamGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_ElThorBeam")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_ElThorBeam>())
                {
                    limb.AddComponent<OPModAbilities_ElThorBeam>();
                    desctext.text = "El Thor: Beam";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_ElThorBeam>());
                    desctext.text = "";
                }
            }
        }

        private void SangoGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Sango")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Sango>())
                {
                    limb.AddComponent<OPModAbilities_Sango>();
                    desctext.text = "Sango";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Sango>());
                    desctext.text = "";
                }
            }
        }

        private void SangoGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Sango")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Sango>())
                {
                    limb.AddComponent<OPModAbilities_Sango>();
                    desctext.text = "Sango";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Sango>());
                    desctext.text = "";
                }
            }
        }

        private void VariGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Vari")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Vari>())
                {
                    limb.AddComponent<OPModAbilities_Vari>();
                    desctext.text = "Vari";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Vari>());
                    desctext.text = "";
                }
            }
        }

        private void VariGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Vari")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Vari>())
                {
                    limb.AddComponent<OPModAbilities_Vari>();
                    desctext.text = "Vari";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Vari>());
                    desctext.text = "";
                }
            }
        }

        private void RaigoGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Raigo")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Raigo>())
                {
                    limb.AddComponent<OPModAbilities_Raigo>();
                    desctext.text = "Raigo";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Raigo>());
                    desctext.text = "";
                }
            }
        }

        private void RaigoGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Raigo")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Raigo>())
                {
                    limb.AddComponent<OPModAbilities_Raigo>();
                    desctext.text = "Raigo";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Raigo>());
                    desctext.text = "";
                }
            }
        }
        #endregion

        #region MokuAbilities
        private void WhiteOutGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_WhiteOut")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_WhiteOut>())
                {
                    limb.AddComponent<OPModAbilities_WhiteOut>();
                    desctext.text = "White Out";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_WhiteOut>());
                    desctext.text = "";
                }
            }
        }

        private void WhiteOutGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_WhiteOut")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_WhiteOut>())
                {
                    limb.AddComponent<OPModAbilities_WhiteOut>();
                    desctext.text = "White Out";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_WhiteOut>());
                    desctext.text = "";
                }
            }
        }

        private void WhiteBlowGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_WhiteBlow")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_WhiteBlow>())
                {
                    limb.AddComponent<OPModAbilities_WhiteBlow>();
                    desctext.text = "White Blow";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_WhiteBlow>());
                    desctext.text = "";
                }
            }
        }

        private void WhiteBlowGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_WhiteBlow")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_WhiteBlow>())
                {
                    limb.AddComponent<OPModAbilities_WhiteBlow>();
                    desctext.text = "White Blow";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_WhiteBlow>());
                    desctext.text = "";
                }
            }
        }

        private void WhiteStrikeGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_WhiteStrike")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_WhiteStrike>())
                {
                    limb.AddComponent<OPModAbilities_WhiteStrike>();
                    desctext.text = "White Strike";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_WhiteStrike>());
                    desctext.text = "";
                }
            }
        }

        private void WhiteStrikeGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_WhiteStrike")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_WhiteStrike>())
                {
                    limb.AddComponent<OPModAbilities_WhiteStrike>();
                    desctext.text = "White Strike";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_WhiteStrike>());
                    desctext.text = "";
                }
            }
        }

        private void WhiteSnakeGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_WhiteSnake")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_WhiteSnake>())
                {
                    limb.AddComponent<OPModAbilities_WhiteSnake>();
                    desctext.text = "White Snake";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_WhiteSnake>());
                    desctext.text = "";
                }
            }
        }

        private void WhiteSnakeGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_WhiteSnake")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_WhiteSnake>())
                {
                    limb.AddComponent<OPModAbilities_WhiteSnake>();
                    desctext.text = "White Snake";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_WhiteSnake>());
                    desctext.text = "";
                }
            }
        }
        #endregion

        #region BaseGomuAbilities
        private void GomuGomuNoPistolGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoPistol")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoPistol>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoPistol>();
                    desctext.text = "Gomu Gomu no Pistol";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoPistol>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoPistolGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoPistol")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoPistol>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoPistol>();
                    desctext.text = "Gomu Gomu no Pistol";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoPistol>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoBazookaGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoBazooka")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoBazooka>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoBazooka>();
                    desctext.text = "Gomu Gomu no Bazooka";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoBazooka>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoBazookaGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoBazooka")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoBazooka>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoBazooka>();
                    desctext.text = "Gomu Gomu no Bazooka";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoBazooka>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoRocketGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoRocket")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoRocket>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoRocket>();
                    desctext.text = "Gomu Gomu no Rocket";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoRocket>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoRocketGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoRocket")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoRocket>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoRocket>();
                    desctext.text = "Gomu Gomu no Rocket";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoRocket>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoGatlingGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoGatling")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoGatling>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoGatling>();
                    desctext.text = "Gomu Gomu no Gatling";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoGatling>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoGatlingGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoGatling")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoGatling>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoGatling>();
                    desctext.text = "Gomu Gomu no Gatling";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoGatling>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoBulletGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoBullet")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoBullet>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoBullet>();
                    desctext.text = "Gomu Gomu no Bullet";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoBullet>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoBulletGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoBullet")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoBullet>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoBullet>();
                    desctext.text = "Gomu Gomu no Bullet";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoBullet>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoStampGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoStamp")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoStamp>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoStamp>();
                    desctext.text = "Gomu Gomu no Stamp";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoStamp>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoStampGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoStamp")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoStamp>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoStamp>();
                    desctext.text = "Gomu Gomu no Stamp";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoStamp>());
                    desctext.text = "";
                }
            }
        }
        #endregion

        #region Gear2
        private void Gear2Gui()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Gomu_Gear2")
                    {
                        if (components.ToString().Contains("OPModTransformations_Gomu"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Gomu_Gear2>())
                {
                    limb.AddComponent<OPModTransformations_Gomu_Gear2>();
                    desctext.text = "Gear Second";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Gomu_Gear2>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetPistolGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetPistol")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetPistol>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetPistol>();
                    desctext.text = "Gomu Gomu no Pistol";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetPistol>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetPistolGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetPistol")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetPistol>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetPistol>();
                    desctext.text = "Gomu Gomu no Pistol";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetPistol>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetBazookaGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetBazooka")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetBazooka>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetBazooka>();
                    desctext.text = "Gomu Gomu no Jet Bazooka";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetBazooka>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetBazookaGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetBazooka")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetBazooka>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetBazooka>();
                    desctext.text = "Gomu Gomu no Jet Bazooka";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetBazooka>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetRocketGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetRocket")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetRocket>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetRocket>();
                    desctext.text = "Gomu Gomu no Jet Rocket";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetRocket>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetRocketGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetRocket")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetRocket>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetRocket>();
                    desctext.text = "Gomu Gomu no Jet Rocket";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetRocket>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetGatlingGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetGatling")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetGatling>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetGatling>();
                    desctext.text = "Gomu Gomu no Jet Gatling";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetGatling>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetGatlingGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetGatling")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetGatling>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetGatling>();
                    desctext.text = "Gomu Gomu no Jet Gatling";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetGatling>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetBulletGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetBullet")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetBullet>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetBullet>();
                    desctext.text = "Gomu Gomu no Jet Bullet";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetBullet>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetBulletGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetBullet")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetBullet>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetBullet>();
                    desctext.text = "Gomu Gomu no Jet Bullet";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetBullet>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetStampGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetStamp")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetStamp>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetStamp>();
                    desctext.text = "Gomu Gomu no Jet Stamp";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetStamp>());
                    desctext.text = "";
                }
            }
        }

        private void GomuGomuNoJetStampGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GomuGomuNoJetStamp")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GomuGomuNoJetStamp>())
                {
                    limb.AddComponent<OPModAbilities_GomuGomuNoJetStamp>();
                    desctext.text = "Gomu Gomu no Jet Stamp";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GomuGomuNoJetStamp>());
                    desctext.text = "";
                }
            }
        }
        #endregion

        #region HieLogia
        private void HieLogiaInvulnerabilityGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                        desctext.text = "Enable Hie Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaInvulnerabilityGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Hie_HieInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.gameObject.AddComponent<OPModTransformations_Hie_HieInvulnerability>();
                    }

                    desctext.text = "Enable Hie Logia Invulnerability";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_HieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void HieLogiaTransformationGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_HieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Hie_HieTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.gameObject.AddComponent<OPModTransformations_Hie_HieTransform>();
                        desctext.text = "Enable Hie Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Hie Logia Transformation On This Limb";
                    }
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.gameObject.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Hie_NoHieTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoHieLogiaInvulnerabilityGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Hie_NoHieTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Hie_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Hie_NoHieTransform>())
                {
                    limb.gameObject.AddComponent<OPModTransformations_Hie_NoHieTransform>();
                    desctext.text = "Disable Hie Logia Defence";
                }
            }
        }
        #endregion

        #region GoroLogia
        private void GoroLogiaInvulnerabilityGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                        desctext.text = "Enable Goro Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaInvulnerabilityGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Goro_GoroInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.gameObject.AddComponent<OPModTransformations_Goro_GoroInvulnerability>();
                    }

                    desctext.text = "Enable Goro Logia Invulnerability";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_GoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void GoroLogiaTransformationGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_GoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Goro_GoroTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.gameObject.AddComponent<OPModTransformations_Goro_GoroTransform>();
                        desctext.text = "Enable Goro Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Goro Logia Transformation On This Limb";
                    }
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.gameObject.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Goro_NoGoroTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoGoroLogiaInvulnerabilityGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Goro_NoGoroTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Goro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Goro_NoGoroTransform>())
                {
                    limb.gameObject.AddComponent<OPModTransformations_Goro_NoGoroTransform>();
                    desctext.text = "Disable Goro Logia Defence";
                }
            }
        }
        #endregion

        #region MokuLogia
        private void MokuLogiaInvulnerabilityGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                        desctext.text = "Enable Moku Logia Invulnerability";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Invulnerability On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaInvulnerabilityGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuInvulnerability")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Moku_MokuInvulnerability>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.gameObject.AddComponent<OPModTransformations_Moku_MokuInvulnerability>();
                    }

                    desctext.text = "Enable Moku Logia Invulnerability";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuInvulnerability>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_MokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void MokuLogiaTransformationGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_MokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Moku_MokuTransform>())
                {
                    if (!limb.gameObject.GetComponent<LimbBehaviour>().IsDismembered && limb.gameObject.GetComponent<LimbBehaviour>().Health > 0)
                    {
                        limb.gameObject.AddComponent<OPModTransformations_Moku_MokuTransform>();
                        desctext.text = "Enable Moku Logia Transformation";
                    }

                    else
                    {
                        desctext.text = "You Cannot Enable Moku Logia Transformation On This Limb";
                    }
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.gameObject.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModTransformations_Moku_NoMokuTransform>());
                    desctext.text = "";
                }
            }
        }

        private void NoMokuLogiaInvulnerabilityGuiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Moku_NoMokuTransform")
                    {
                        if (components.ToString().Contains("OPModTransformations_Moku_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Moku_NoMokuTransform>())
                {
                    limb.gameObject.AddComponent<OPModTransformations_Moku_NoMokuTransform>();
                    desctext.text = "Disable Moku Logia Defence";
                }
            }
        }
        #endregion

        #region Black Leg Abilities
        private void CollierShootGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_CollierShoot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_CollierShoot>())
                {
                    limb.AddComponent<OPModAbilities_CollierShoot>();
                    desctext.text = "Collier Shoot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_CollierShoot>());
                    desctext.text = "";
                }
            }
        }

        private void CollierShootGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_CollierShoot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_CollierShoot>())
                {
                    limb.AddComponent<OPModAbilities_CollierShoot>();
                    desctext.text = "Collier Shoot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_CollierShoot>());
                    desctext.text = "";
                }
            }
        }

        private void MoutonShotGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_MoutonShot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_MoutonShot>())
                {
                    limb.AddComponent<OPModAbilities_MoutonShot>();
                    desctext.text = "Mouton Shot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_MoutonShot>());
                    desctext.text = "";
                }
            }
        }

        private void MoutonShotGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_MoutonShot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_MoutonShot>())
                {
                    limb.AddComponent<OPModAbilities_MoutonShot>();
                    desctext.text = "Mouton Shot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_MoutonShot>());
                    desctext.text = "";
                }
            }
        }

        private void FlanchetShootGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_FlanchetShoot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_FlanchetShoot>())
                {
                    limb.AddComponent<OPModAbilities_FlanchetShoot>();
                    desctext.text = "Flanchet Shoot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_FlanchetShoot>());
                    desctext.text = "";
                }
            }
        }

        private void FlanchetShootGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_FlanchetShoot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_FlanchetShoot>())
                {
                    limb.AddComponent<OPModAbilities_FlanchetShoot>();
                    desctext.text = "Flanchet Shoot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_FlanchetShoot>());
                    desctext.text = "";
                }
            }
        }

        private void JoueShootGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_JoueShoot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_JoueShoot>())
                {
                    limb.AddComponent<OPModAbilities_JoueShoot>();
                    desctext.text = "Joue Shoot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_JoueShoot>());
                    desctext.text = "";
                }
            }
        }

        private void JoueShootGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_JoueShoot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_JoueShoot>())
                {
                    limb.AddComponent<OPModAbilities_JoueShoot>();
                    desctext.text = "Joue Shoot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_JoueShoot>());
                    desctext.text = "";
                }
            }
        }

        private void VeauShotGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_VeauShot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_VeauShot>())
                {
                    limb.AddComponent<OPModAbilities_VeauShot>();
                    desctext.text = "Veau Shot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_VeauShot>());
                    desctext.text = "";
                }
            }
        }

        private void VeauShotGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_VeauShot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_VeauShot>())
                {
                    limb.AddComponent<OPModAbilities_VeauShot>();
                    desctext.text = "Veau Shot";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_VeauShot>());
                    desctext.text = "";
                }
            }
        }

        private void ConcasseGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Concasse")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Concasse>())
                {
                    limb.AddComponent<OPModAbilities_Concasse>();
                    desctext.text = "Concasse";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Concasse>());
                    desctext.text = "";
                }
            }
        }

        private void ConcasseGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Concasse")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Concasse>())
                {
                    limb.AddComponent<OPModAbilities_Concasse>();
                    desctext.text = "Concasse";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Concasse>());
                    desctext.text = "";
                }
            }
        }

        private void ExtraHachiGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_ExtraHachi")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_ExtraHachi>())
                {
                    limb.AddComponent<OPModAbilities_ExtraHachi>();
                    desctext.text = "Extra Hachi";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_ExtraHachi>());
                    desctext.text = "";
                }
            }
        }

        private void ExtraHachiGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_ExtraHachi")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_ExtraHachi>())
                {
                    limb.AddComponent<OPModAbilities_ExtraHachi>();
                    desctext.text = "Extra Hachi";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_ExtraHachi>());
                    desctext.text = "";
                }
            }
        }
        #endregion

        #region Kiro Abilities

        private void OneKiloPressGui()
        {
            foreach (var limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Kiro_OneKiloPress")
                    {
                        if (components.ToString().Contains("OPModTransformations_Kiro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Kiro_OneKiloPress>())
                {
                    limb.gameObject.AddComponent<OPModTransformations_Kiro_OneKiloPress>();
                    desctext.text = "1 kilo press";
                }

                else
                {
                    Destroy(limb.gameObject.GetComponent<OPModTransformations_Kiro_OneKiloPress>());
                    desctext.text = "";
                }
            }
        }

        private void TenThousandKiloPressGui()
        {
            foreach (var limb in transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs)
            {
                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModTransformations_Kiro_TenThousandKiloPress")
                    {
                        if (components.ToString().Contains("OPModTransformations_Kiro_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.gameObject.GetComponent<OPModTransformations_Kiro_TenThousandKiloPress>())
                {
                    limb.gameObject.AddComponent<OPModTransformations_Kiro_TenThousandKiloPress>();
                    desctext.text = "10000 kilo press";
                }

                else
                {
                    Destroy(limb.gameObject.GetComponent<OPModTransformations_Kiro_TenThousandKiloPress>());
                    desctext.text = "";
                }
            }
        }
        #endregion

        #region Haki
        private void KenbunshokuHakiGui()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                if (!limb.GetComponent<OPModHaki_Kenbunshoku>())
                {
                    limb.AddComponent<OPModHaki_Kenbunshoku>();
                    desctext.text = "Kenbunshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Kenbunshoku>());
                    desctext.text = "";
                }
            }
        }

        private void HaoshokuHakiGui()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                if (!limb.GetComponent<OPModHaki_Haoshoku>())
                {
                    limb.AddComponent<OPModHaki_Haoshoku>();
                    desctext.text = "Haoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Haoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui0()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[0].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[1].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[2].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[3].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[4].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui5()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[5].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui6()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui7()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[7].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui8()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[8].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui9()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui10()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[10].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui11()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui12()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[12].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiGui13()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                if (!limb.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.AddComponent<OPModHaki_Busoshoku>();
                    desctext.text = "Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());
                    desctext.text = "";
                }
            }
        }

        private void BusoshokuHakiFullBody()
        {
            foreach (var limb in transform.root.GetComponent<PersonBehaviour>().Limbs)
            {
                if (!limb.gameObject.GetComponent<OPModHaki_Busoshoku>())
                {
                    limb.gameObject.AddComponent<OPModHaki_Busoshoku>();

                    desctext.text = "Full Body Busoshoku Haki";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModHaki_Busoshoku>());

                    desctext.text = "";
                }
            }
        }

        #endregion

        #region GuraAbilities

        private void SeaquakeGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Seaquake")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Seaquake>())
                {
                    limb.AddComponent<OPModAbilities_Seaquake>();
                    desctext.text = "Seaquake";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Seaquake>());
                    desctext.text = "";
                }
            }
        }

        private void SeaquakeGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Seaquake")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Seaquake>())
                {
                    limb.AddComponent<OPModAbilities_Seaquake>();
                    desctext.text = "Seaquake";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Seaquake>());
                    desctext.text = "";
                }
            }
        }

        private void SeaquakeGui3()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[6].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Seaquake")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Seaquake>())
                {
                    limb.AddComponent<OPModAbilities_Seaquake>();
                    desctext.text = "Seaquake";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Seaquake>());
                    desctext.text = "";
                }
            }
        }

        private void SeaquakeGui4()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[9].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Seaquake")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Seaquake>())
                {
                    limb.AddComponent<OPModAbilities_Seaquake>();
                    desctext.text = "Seaquake";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Seaquake>());
                    desctext.text = "";
                }
            }
        }

        private void SeaquakeSphereGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_SeaquakeSphere")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_SeaquakeSphere>())
                {
                    limb.AddComponent<OPModAbilities_SeaquakeSphere>();
                    desctext.text = "Seaquake Sphere";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_SeaquakeSphere>());
                    desctext.text = "";
                }
            }
        }

        private void SeaquakeSphereGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_SeaquakeSphere")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_SeaquakeSphere>())
                {
                    limb.AddComponent<OPModAbilities_SeaquakeSphere>();
                    desctext.text = "Seaquake Sphere";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_SeaquakeSphere>());
                    desctext.text = "";
                }
            }
        }

        private void IslandShakerGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IslandShaker")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IslandShaker>())
                {
                    limb.AddComponent<OPModAbilities_IslandShaker>();
                    desctext.text = "Island Shaker";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IslandShaker>());
                    desctext.text = "";
                }
            }
        }

        private void IslandShakerGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_IslandShaker")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_IslandShaker>())
                {
                    limb.AddComponent<OPModAbilities_IslandShaker>();
                    desctext.text = "Island Shaker";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_IslandShaker>());
                    desctext.text = "";
                }
            }
        }

        private void SeaquakeTsunamiGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_SeaquakeTsunami")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_SeaquakeTsunami>())
                {
                    limb.AddComponent<OPModAbilities_SeaquakeTsunami>();
                    desctext.text = "Seaquake Tsunami";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_SeaquakeTsunami>());
                    desctext.text = "";
                }
            }
        }

        private void SeaquakeTsunamiGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_SeaquakeTsunami")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_SeaquakeTsunami>())
                {
                    limb.AddComponent<OPModAbilities_SeaquakeTsunami>();
                    desctext.text = "Seaquake Tsunami";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_SeaquakeTsunami>());
                    desctext.text = "";
                }
            }
        }

        private void HypocenterAttackGui()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                if (other.gameObject.name.Contains("Murakumogiri"))
                {
                    foreach (var components in limb.gameObject.GetComponents(typeof(Component)))
                    {
                        if (components.ToString() != "OPModAbilities_HypocenterAttack")
                        {
                            if (components.ToString().Contains("OPModAbilities_"))
                            {
                                Destroy(components);
                            }
                        }
                    }

                    if (!limb.gameObject.GetComponent<OPModAbilities_HypocenterAttack>())
                    {
                        limb.gameObject.AddComponent<OPModAbilities_HypocenterAttack>().Bisento = other;
                        desctext.text = "Hypocenter Attack (Spoilers)";
                    }

                    else
                    {
                        Destroy(limb.gameObject.GetComponent<OPModAbilities_HypocenterAttack>());
                        desctext.text = "";
                    }
                }
            }

            else
            {
                desctext.text = "You Need To Hold Murakumogiri In Your Front Hand To Use This Move";
            }
        }

        #endregion

        #region Ope Abilities

        private void RoomGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                if (!limb.GetComponent<OPModSpecialAbilities_Room>())
                {
                    limb.AddComponent<OPModSpecialAbilities_Room>();
                    desctext.text = "Room";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModSpecialAbilities_Room>());
                    desctext.text = "";
                }
            }
        }

        private void RoomGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                if (!limb.GetComponent<OPModSpecialAbilities_Room>())
                {
                    limb.AddComponent<OPModSpecialAbilities_Room>();
                    desctext.text = "Room";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModSpecialAbilities_Room>());
                    desctext.text = "";
                }
            }
        }

        private void ShamblesGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Shambles")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Shambles>())
                {
                    limb.AddComponent<OPModAbilities_Shambles>();
                    desctext.text = "Shambles";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Shambles>());
                    desctext.text = "";
                }
            }
        }

        private void ShamblesGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Shambles")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Shambles>())
                {
                    limb.AddComponent<OPModAbilities_Shambles>();
                    desctext.text = "Shambles";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Shambles>());
                    desctext.text = "";
                }
            }
        }

        private void TaktGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModSpecialAbilities_Takt")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModSpecialAbilities_Takt>())
                {
                    limb.AddComponent<OPModSpecialAbilities_Takt>();
                    desctext.text = "Takt";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModSpecialAbilities_Takt>());
                    desctext.text = "";
                }
            }
        }

        private void TaktGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModSpecialAbilities_Takt")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModSpecialAbilities_Takt>())
                {
                    limb.AddComponent<OPModSpecialAbilities_Takt>();
                    desctext.text = "Takt";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModSpecialAbilities_Takt>());
                    desctext.text = "";
                }
            }
        }

        private void MesGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Mes")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Mes>())
                {
                    limb.AddComponent<OPModAbilities_Mes>();
                    desctext.text = "Mes";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Mes>());
                    desctext.text = "";
                }
            }
        }

        private void MesGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_Mes")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_Mes>())
                {
                    limb.AddComponent<OPModAbilities_Mes>();
                    desctext.text = "Mes";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_Mes>());
                    desctext.text = "";
                }
            }
        }

        private void CounterShockGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_CounterShock")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_CounterShock>())
                {
                    limb.AddComponent<OPModAbilities_CounterShock>();
                    desctext.text = "CounterShock";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_CounterShock>());
                    desctext.text = "";
                }
            }
        }

        private void CounterShockGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_CounterShock")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_CounterShock>())
                {
                    limb.AddComponent<OPModAbilities_CounterShock>();
                    desctext.text = "CounterShock";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_CounterShock>());
                    desctext.text = "";
                }
            }
        }

        private void ShinzoMassageGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_ShinzoMassage")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_ShinzoMassage>())
                {
                    limb.AddComponent<OPModAbilities_ShinzoMassage>();
                    desctext.text = "ShinzoMassage";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_ShinzoMassage>());
                    desctext.text = "";
                }
            }
        }

        private void ShinzoMassageGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_ShinzoMassage")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_ShinzoMassage>())
                {
                    limb.AddComponent<OPModAbilities_ShinzoMassage>();
                    desctext.text = "ShinzoMassage";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_ShinzoMassage>());
                    desctext.text = "";
                }
            }
        }

        private void InjectionShotGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                foreach (var components in other.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_InjectionShot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!other.GetComponent<OPModAbilities_InjectionShot>())
                {
                    other.AddComponent<OPModAbilities_InjectionShot>().User = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;
                    desctext.text = "Injection Shot";
                }

                else
                {
                    Destroy(other.GetComponent<OPModAbilities_InjectionShot>());
                    desctext.text = "";
                }
            }

            else
            {
                desctext.text = "You need a weapon to use this move";
            }
        }

        private void InjectionShotGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().isHolding)
            {
                var other = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject.GetComponent<GripBehaviour>().CurrentlyHolding.gameObject;

                foreach (var components in other.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_InjectionShot")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!other.GetComponent<OPModAbilities_InjectionShot>())
                {
                    other.AddComponent<OPModAbilities_InjectionShot>().User = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;
                    desctext.text = "Injection Shot";
                }

                else
                {
                    Destroy(other.GetComponent<OPModAbilities_InjectionShot>());
                    desctext.text = "";
                }
            }

            else
            {
                desctext.text = "You need a weapon to use this move";
            }
        }

        private void GammaKnifeGui1()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[11].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GammaKnife")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GammaKnife>())
                {
                    limb.AddComponent<OPModAbilities_GammaKnife>();
                    desctext.text = "GammaKnife";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GammaKnife>());
                    desctext.text = "";
                }
            }
        }

        private void GammaKnifeGui2()
        {
            if (transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13] != null)
            {
                var limb = transform.root.gameObject.GetComponent<PersonBehaviour>().Limbs[13].gameObject;

                foreach (Component components in limb.gameObject.GetComponents(typeof(Component)))
                {
                    if (components.ToString() != "OPModAbilities_GammaKnife")
                    {
                        if (components.ToString().Contains("OPModAbilities_"))
                        {
                            Destroy(components);
                        }
                    }
                }

                if (!limb.GetComponent<OPModAbilities_GammaKnife>())
                {
                    limb.AddComponent<OPModAbilities_GammaKnife>();
                    desctext.text = "GammaKnife";
                }

                else
                {
                    Destroy(limb.GetComponent<OPModAbilities_GammaKnife>());
                    desctext.text = "";
                }
            }
        }
        #endregion
    }
}
